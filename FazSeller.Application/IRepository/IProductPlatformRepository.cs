
using FazSeller.Application.DTOs;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IProductPlatformRepository
    {
        Task<ProductPlatform?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PagedResponse<ProductPlatform>> GetAllAsync(long companyId, ProductPlatformFilterRequest filter, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatform>> GetByProductIdAsync(long productId, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatform>> GetByPlatformAccountIdAsync(long platformAccountId, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatform>> GetPendingSyncAsync(long platformAccountId, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatform>> GetActiveForRefreshAsync(
            long companyId, IReadOnlyCollection<long>? productIds = null, long? platformAccountId = null,
            bool onlyDefaultWarehouse = false, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatform>> GetByAccountAndProductIdsAsync(long platformAccountId, long companyId, IEnumerable<long> productIds, CancellationToken ct = default);
        Task<bool> ExistsAsync(long productId, long platformAccountId, CancellationToken ct = default);
        void Add(ProductPlatform productPlatform);
    }
}