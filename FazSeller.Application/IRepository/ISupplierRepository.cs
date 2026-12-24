using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.IRepository
{
    public interface ISupplierRepository
    {
        Task<bool> ExistsDocumentAsync(long companyId, IdentityDocumentType documentType, string documentNumber,long? excludeId, CancellationToken ct);
        Task<List<Supplier>> GetAllAsync(long companyId, CancellationToken ct);
        Task<Supplier?> GetByIdAsync(long id, long companyId, CancellationToken ct);
        Task<bool> ExistsDocumentAsync(long companyId, string documentNumber, long? excludeId, CancellationToken ct);
        Task<bool> HasPurchasesAsync(long id, CancellationToken ct);
        void Add(Supplier supplier);
        void Remove(Supplier supplier);
    }
}