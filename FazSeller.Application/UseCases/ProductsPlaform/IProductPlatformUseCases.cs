
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.ProductsPlaform
{
    public interface IProductPlatformUseCases
    {
        Task<PagedResponse<ProductPlatformResponse>> GetAllAsync(long companyId, ProductPlatformFilterRequest filter, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatformResponse>> GetByProductIdAsync(long productId, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatformResponse>> GetByPlatformAccountIdAsync(long platformAccountId, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ProductPlatformResponse>> GetPendingSyncAsync(long platformAccountId, long companyId, CancellationToken ct = default);
        Task<ProductPlatformResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<ProductPlatformResponse> CreateAsync(long companyId, CreateProductPlatformRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> ChangePlatformSkuAsync(long id, long companyId, ChangePlatformSkuRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> UpdatePriceAsync(long id, long companyId, UpdatePriceRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> UpdateStockAsync(long id, long companyId, UpdateStockRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> UpdatePriceAndStockAsync(long id, long companyId, UpdatePriceAndStockRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> MarkAsSyncedAsync(long id, long companyId, MarkAsSyncedRequest request, CancellationToken ct = default);
        Task MarkAsErrorAsync(long id, long companyId, CancellationToken ct = default);
        Task DeactivateAsync(long id, long companyId, CancellationToken ct = default);
        Task ActivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}