using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Common;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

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

            var supplier = Supplier.Create(
                companyId, request.Name, request.DocumentType, request.DocumentNumber,
                request.Address, request.Phone, request.Email, request.ContactName);

            _repository.Add(supplier);
            await _unitOfWork.SaveChangesAsync(ct);

            return Map(supplier);
        }

        public async Task<SupplierResponse> UpdateAsync(long id, long companyId, SupplierRequest request, CancellationToken ct)
        {
            var supplier = await FindAsync(id, companyId, ct);
            await ValidateAsync(companyId, request, id, ct);

            supplier.Update(
                request.Name, request.DocumentType, request.DocumentNumber,
                request.Address, request.Phone, request.Email, request.ContactName);

            await _unitOfWork.SaveChangesAsync(ct);

            return Map(supplier);
        }

        public async Task SetActiveAsync(long id, long companyId, bool isActive, CancellationToken ct)
        {
            var supplier = await FindAsync(id, companyId, ct);
            supplier.SetActive(isActive);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(long id, long companyId, CancellationToken ct)
        {
            var supplier = await FindAsync(id, companyId, ct);

            if (await _repository.HasPurchasesAsync(id, ct))
                throw new ConflictException("No se puede eliminar un proveedor con compras. Desactívalo.");

            _repository.Remove(supplier);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task ValidateAsync(long companyId, SupplierRequest request, long? excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("El nombre es obligatorio.");

            IdentityDocumentType? type;
            string? number;
            try
            {
                (type, number) = IdentityDocument.Normalize(request.DocumentType, request.DocumentNumber);
            }
            catch (ArgumentException ex)
            {
                throw new ValidationException(ex.Message);
            }

            if (type is null || number is null) return;

            if (await _repository.ExistsDocumentAsync(
                    companyId, type.Value, number, excludeId, ct))
                throw new ConflictException("Ya existe un proveedor con ese documento.");
        }

        private async Task<Supplier> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _repository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El proveedor con ID {id} no fue encontrado.");

        private static SupplierResponse Map(Supplier s) => new(
            s.Id, s.Name, s.DocumentType, s.DocumentNumber,
            s.Address, s.Phone, s.Email, s.ContactName, s.IsActive);
    }
}