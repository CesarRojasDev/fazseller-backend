
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreateProductPlatformRequest(
          long ProductId,
          long PlatformAccountId,
          string? PlatformSku,
          decimal? CurrentPrice,
          int? CurrentStock
      );

    public record ChangePlatformSkuRequest(string? PlatformSku);
    public record UpdatePriceRequest(decimal? Price);
    public record UpdateStockRequest(int? Stock);
    public record UpdatePriceAndStockRequest(decimal? Price, int? Stock);
    public record MarkAsSyncedRequest(decimal? SentPrice, int? SentStock);

    public record ProductPlatformFilterRequest(
        long? ProductId = null,
        long? PlatformAccountId = null,
        ProductPlatformStatus? Status = null,
        bool? IsActive = null,
        int Page = 1,
        int PageSize = 20
    );

    public record ProductPlatformResponse(
        long Id,
        long ProductId,
        long PlatformAccountId,
        string? PlatformSku,
        decimal? CurrentPrice,
        int? CurrentStock,
        decimal? SentPrice,
        int? SentStock,
        ProductPlatformStatus Status,
        bool IsActive,
        bool HasPendingChanges,
        DateTime? LastUpdatedAt
    );
}