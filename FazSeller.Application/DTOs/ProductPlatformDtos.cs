
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    // Sin CurrentPrice, el precio se calcula con las reglas de la cuenta.
    // StockLimit es un tope opcional: sin valor, se publica todo el stock del almacén.
    public record CreateProductPlatformRequest(
          long ProductId,
          long PlatformAccountId,
          string? PlatformSku,
          decimal? CurrentPrice,
          int? StockLimit = null,
          string? ListingUrl = null
      );

    public record ChangePlatformSkuRequest(string? PlatformSku);
    public record ChangeListingUrlRequest(string? ListingUrl);
    public record UpdatePriceRequest(decimal? Price);          // deja el precio fijo
    public record UpdateStockLimitRequest(int? StockLimit);    // null = sin tope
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
        DateTime? LastUpdatedAt,
        string? ListingUrl,
        ListingPriceMode PriceMode,
        int? StockLimit,
        ListingPricingResponse Pricing
    );
}