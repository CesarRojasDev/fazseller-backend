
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
        Task<ProductPlatformResponse> UseAutomaticPriceAsync(long id, long companyId, CancellationToken ct = default);
        Task<ProductPlatformResponse> ChangeStockLimitAsync(long id, long companyId, UpdateStockLimitRequest request, CancellationToken ct = default);
        Task<ProductPlatformResponse> ChangeListingUrlAsync(long id, long companyId, ChangeListingUrlRequest request, CancellationToken ct = default);

        // Precio y ganancia antes de publicar. Sin price, usa el precio automático.
        Task<ListingPricingResponse> PreviewPriceAsync(long productId, long platformAccountId, decimal? price, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<ListingPriceHistoryResponse>> GetPriceHistoryAsync(long id, long companyId, CancellationToken ct = default);
        Task<ProductPlatformResponse> MarkAsSyncedAsync(long id, long companyId, MarkAsSyncedRequest request, CancellationToken ct = default);
        Task MarkAsErrorAsync(long id, long companyId, CancellationToken ct = default);
        Task DeactivateAsync(long id, long companyId, CancellationToken ct = default);
        Task ActivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}