using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Categories
{
    public class CategoryUseCases : ICategoryUseCases
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CategoryUseCases(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CategoryResponse>> GetAllAsync(
            long companyId, bool includeInactive, CancellationToken ct = default) =>
            (await _categoryRepository.GetAllAsync(companyId, includeInactive, ct))
                .Select(MapToResponse)
                .ToList();

        public async Task<CategoryResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindAsync(id, companyId, ct));

        public async Task<CategoryResponse> CreateAsync(
            long companyId, CreateCategoryRequest request, CancellationToken ct = default)
        {
            await EnsureUniqueNameAsync(companyId, request.Name, null, ct);

            var category = Category.Create(companyId, request.Name);

            _categoryRepository.Add(category);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(category);
        }

        public async Task<CategoryResponse> UpdateAsync(
            long id, long companyId, UpdateCategoryRequest request, CancellationToken ct = default)
        {
            var category = await FindAsync(id, companyId, ct);
            await EnsureUniqueNameAsync(companyId, request.Name, id, ct);

            category.Rename(request.Name);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(category);
        }

        public Task<CategoryResponse> SaveAttributesAsync(
            long id, long companyId, SaveCategoryAttributesRequest request, CancellationToken ct = default)
        {
            if (request.Attributes is null)
                throw new ValidationException("Envía la lista de atributos. Para quitarlos todos, envíala vacía.");

            var inputs = request.Attributes
                .Select(a => new CategoryAttributeInput(a.Key, a.Label, a.Type, a.Options, a.MaxLength, a.Unit))
                .ToList();

            return ChangeAttributesAsync(id, companyId, category => category.SetAttributes(inputs), ct);
        }

        public Task<CategoryResponse> AddAttributeOptionAsync(
            long id, long companyId, string key, AddAttributeOptionRequest request, CancellationToken ct = default) =>
            ChangeAttributesAsync(id, companyId, category => category.AddAttributeOption(key, request.Option), ct);

        public async Task<CategoryResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var category = await FindAsync(id, companyId, ct);

            category.Activate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(category);
        }

        public async Task<CategoryResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var category = await FindAsync(id, companyId, ct);

            if (category.IsDefault)
                throw new ConflictException("No se puede desactivar la categoría principal.");

            category.Deactivate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(category);
        }

        private async Task<CategoryResponse> ChangeAttributesAsync(
            long id, long companyId, Action<Category> change, CancellationToken ct)
        {
            CategoryResponse response = null!;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var category = await _categoryRepository.GetByIdForUpdateAsync(id, companyId, ct)
                    ?? throw new NotFoundException($"La categoría con ID {id} no fue encontrada.");

                change(category);
                await _unitOfWork.SaveChangesAsync(ct);
                response = MapToResponse(category);
            }, ct);

            return response;
        }

        private async Task<Category> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _categoryRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La categoría con ID {id} no fue encontrada.");

        private async Task EnsureUniqueNameAsync(long companyId, string name, long? excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (await _categoryRepository.ExistsNameAsync(companyId, name.Trim(), excludeId, ct))
                throw new ConflictException("Ya existe una categoría con ese nombre.");
        }

        private static CategoryResponse MapToResponse(Category c) =>
            new(c.Id, c.Name, c.IsDefault, c.IsActive,
                c.Attributes
                    .Select(a => new CategoryAttributeDto(a.Key, a.Label, a.Type, a.Options, a.MaxLength, a.Unit))
                    .ToList());
    }
}
