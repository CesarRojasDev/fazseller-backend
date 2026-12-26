using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Brands
{
    public class BrandUseCases : IBrandUseCases
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BrandUseCases(IBrandRepository brandRepository, IUnitOfWork unitOfWork)
        {
            _brandRepository = brandRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<BrandResponse>> GetAllAsync(
            long companyId, bool includeInactive, CancellationToken ct = default) =>
            (await _brandRepository.GetAllAsync(companyId, includeInactive, ct))
                .Select(MapToResponse)
                .ToList();

        public async Task<BrandResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindAsync(id, companyId, ct));

        public async Task<BrandResponse> CreateAsync(
            long companyId, CreateBrandRequest request, CancellationToken ct = default)
        {
            await EnsureUniqueNameAsync(companyId, request.Name, null, ct);

            var usedCodes = await _brandRepository.GetCodesAsync(companyId, null, ct);
            var code = string.IsNullOrWhiteSpace(request.Code)
                ? Brand.SuggestCode(request.Name, usedCodes)
                : request.Code;

            var brand = Brand.Create(companyId, request.Name, code);
            EnsureUniqueCode(brand, usedCodes);

            _brandRepository.Add(brand);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(brand);
        }

        public async Task<BrandResponse> UpdateAsync(
            long id, long companyId, UpdateBrandRequest request, CancellationToken ct = default)
        {
            var brand = await FindAsync(id, companyId, ct);
            await EnsureUniqueNameAsync(companyId, request.Name, id, ct);

            brand.Update(request.Name, string.IsNullOrWhiteSpace(request.Code) ? brand.Code : request.Code);
            EnsureUniqueCode(brand, await _brandRepository.GetCodesAsync(companyId, id, ct));
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(brand);
        }

        public async Task<BrandResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var brand = await FindAsync(id, companyId, ct);

            brand.Activate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(brand);
        }

        public async Task<BrandResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var brand = await FindAsync(id, companyId, ct);

            brand.Deactivate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(brand);
        }

        private async Task<Brand> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _brandRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La marca con ID {id} no fue encontrada.");

        private async Task EnsureUniqueNameAsync(long companyId, string name, long? excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (await _brandRepository.ExistsNameAsync(companyId, name.Trim(), excludeId, ct))
                throw new ConflictException("Ya existe una marca con ese nombre.");
        }

        private static void EnsureUniqueCode(Brand brand, HashSet<string> usedCodes)
        {
            if (usedCodes.Contains(brand.Code))
                throw new ConflictException($"La abreviatura '{brand.Code}' ya se usa en otra marca.");
        }

        private static BrandResponse MapToResponse(Brand b) => new(b.Id, b.Name, b.Code, b.IsActive);
    }
}
