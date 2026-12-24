using FazSeller.Application.DTOs;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.IRepository
{
    public interface IPurchaseRepository
    {
        Task<bool> WarehouseExistsAsync(long companyId, long warehouseId, CancellationToken ct = default);
        Task<Dictionary<long, string>> GetUserNamesAsync(List<long> ids, CancellationToken ct);
        Task<Purchase?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PagedResponse<Purchase>> GetAllAsync(long companyId, PurchaseFilterRequest filter, CancellationToken ct = default);
        Task<bool> SupplierExistsAsync(long companyId, long supplierId, CancellationToken ct = default);
        Task<int> CountProductsAsync(long companyId, IReadOnlyCollection<long> productIds, CancellationToken ct = default);
        Task<bool> ExistsDocumentAsync(long companyId, long supplierId, PurchaseDocumentType type, string number, CancellationToken ct = default);
        void Add(Purchase purchase);
        void AddStockMovement(StockMovement movement);
    }
}