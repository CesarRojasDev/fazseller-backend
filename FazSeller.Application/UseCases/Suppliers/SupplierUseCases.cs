using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Supplies
{
    public class SupplierUseCases : ISupplierUseCases
    {
        private readonly ISupplierRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public SupplierUseCases(ISupplierRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SupplierResponse>> GetAllAsync(long companyId, CancellationToken ct) =>
            (await _repository.GetAllAsync(companyId, ct)).Select(Map).ToList();

        public async Task<SupplierResponse> GetByIdAsync(long id, long companyId, CancellationToken ct) =>
            Map(await FindAsync(id, companyId, ct));

        public async Task<SupplierResponse> CreateAsync(long companyId, SupplierRequest request, CancellationToken ct)
        {
            await ValidateAsync(companyId, request, null, ct);

            var supplier = Supplier.Create(companyId, request.Name, request.DocumentNumber);
            _repository.Add(supplier);
            await _unitOfWork.SaveChangesAsync(ct);

            return Map(supplier);
        }

        public async Task<SupplierResponse> UpdateAsync(long id, long companyId, SupplierRequest request, CancellationToken ct)
        {
            var supplier = await FindAsync(id, companyId, ct);
            await ValidateAsync(companyId, request, id, ct);

            supplier.Update(request.Name, request.DocumentNumber);
            await _unitOfWork.SaveChangesAsync(ct);

            return Map(supplier);
        }

        public async Task DeleteAsync(long id, long companyId, CancellationToken ct)
        {
            var supplier = await FindAsync(id, companyId, ct);

            if (await _repository.HasPurchasesAsync(id, ct))
                throw new ConflictException("No se puede eliminar un proveedor con compras registradas.");

            _repository.Remove(supplier);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task ValidateAsync(long companyId, SupplierRequest request, long? excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("El nombre es obligatorio.");

            var document = request.DocumentNumber?.Trim();
            if (string.IsNullOrEmpty(document)) return;

            if (document.Length is not (8 or 11) || !document.All(char.IsDigit))
                throw new ValidationException("Ingresa un DNI de 8 dígitos o un RUC de 11.");

            if (await _repository.ExistsDocumentAsync(companyId, document, excludeId, ct))
                throw new ConflictException("Ya existe un proveedor con ese documento.");
        }

        private async Task<Supplier> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _repository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El proveedor con ID {id} no fue encontrado.");

        private static SupplierResponse Map(Supplier s) => new(s.Id, s.Name, s.DocumentNumber);
    }
}