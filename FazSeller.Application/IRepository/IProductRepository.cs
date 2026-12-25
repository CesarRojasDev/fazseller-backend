
using FazSeller.Application.DTOs;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PagedResponse<Product>> GetAllAsync(long companyId, ProductFilterRequest filter, CancellationToken ct = default);
        Task<IReadOnlyList<Product>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<Product>> GetByCompanyIdAndSkusAsync(long companyId, IEnumerable<string> skus, CancellationToken ct = default);
        Task<bool> ExistsBySkuAsync(long companyId, string sku, CancellationToken ct = default);
        Task<List<string>> GetSkusStartingWithAsync(long companyId, string start, CancellationToken ct = default);
        Task<int> CountByCompanyIdAsync(long companyId, CancellationToken ct = default);
        void Add(Product product);
        void Update(Product product);
        void AddStockMovement(StockMovement movement);
    }
}