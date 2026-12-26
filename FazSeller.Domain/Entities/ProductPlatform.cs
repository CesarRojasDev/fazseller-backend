using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class ProductPlatform : EntityBase
    {
        private const int MaxUrlLength = 500;

        public long ProductId { get; private set; }
        public long PlatformAccountId { get; private set; }
        public string? PlatformSku { get; private set; }
        public string? ListingUrl { get; private set; }
        public ListingPriceMode PriceMode { get; private set; } = ListingPriceMode.Fixed;
        public int? StockLimit { get; private set; }        // tope a publicar; null = todo el stock del almacén
        public decimal? CurrentPrice { get; private set; }  // el que debería tener la publicación
        public int? CurrentStock { get; private set; }
        public decimal? SentPrice { get; private set; }     // el último publicado en la plataforma
        public int? SentStock { get; private set; }
        public ProductPlatformStatus Status { get; private set; } = ProductPlatformStatus.Pending;
        public bool IsActive { get; private set; } = true;
        public DateTime? LastUpdatedAt { get; private set; }
        public Product Product { get; private set; } = null!;
        public PlatformAccount PlatformAccount { get; private set; } = null!;

        public bool HasPendingChanges => CurrentPrice != SentPrice || CurrentStock != SentStock;

        private ProductPlatform() { }

        private ProductPlatform(
            long productId,
            long platformAccountId,
            string? platformSku,
            decimal? currentPrice,
            int? stockLimit)
        {
            ProductId = productId;
            PlatformAccountId = platformAccountId;
            PlatformSku = platformSku;
            CurrentPrice = currentPrice;
            PriceMode = currentPrice is null ? ListingPriceMode.Automatic : ListingPriceMode.Fixed;
            StockLimit = stockLimit;
            LastUpdatedAt = DateTime.UtcNow;
            CreatedAt = DateTime.UtcNow;
        }

        // Sin precio, la publicación queda en automático
        public static ProductPlatform Create(
            long productId,
            long platformAccountId,
            string? platformSku = null,
            decimal? currentPrice = null,
            int? stockLimit = null,
            string? listingUrl = null)
        {
            if (productId <= 0)
                throw new ArgumentException("El ProductId es inválido.");

            if (platformAccountId <= 0)
                throw new ArgumentException("El PlatformAccountId es inválido.");

            ValidatePrice(currentPrice);
            ValidateStock(stockLimit);

            var listing = new ProductPlatform(
                productId,
                platformAccountId,
                platformSku?.Trim(),
                currentPrice,
                stockLimit);
            listing.ChangeListingUrl(listingUrl);
            listing.UpdatedAt = null;
            return listing;
        }

        public void ChangePlatformSku(string? platformSku)
        {
            PlatformSku = platformSku?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeListingUrl(string? listingUrl)
        {
            listingUrl = string.IsNullOrWhiteSpace(listingUrl) ? null : listingUrl.Trim();

            if (listingUrl is not null
                && (listingUrl.Length > MaxUrlLength
                    || !Uri.TryCreate(listingUrl, UriKind.Absolute, out var uri)
                    || uri.Scheme is not ("http" or "https")))
                throw new ArgumentException("El enlace debe ser una dirección web válida (https://...).");

            ListingUrl = listingUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetFixedPrice(decimal? price)
        {
            if (price is null) throw new ArgumentException("El precio es obligatorio.");

            UpdatePrice(price);
            PriceMode = ListingPriceMode.Fixed;
            UpdatedAt = DateTime.UtcNow;
        }

        // El precio se calcula aparte, con el costo y las reglas de la cuenta
        public void UseAutomaticPrice()
        {
            PriceMode = ListingPriceMode.Automatic;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeStockLimit(int? stockLimit)
        {
            ValidateStock(stockLimit);
            StockLimit = stockLimit;
            UpdatedAt = DateTime.UtcNow;
        }

        // Se publica el menor entre el stock del almacén y el tope
        public void RefreshStock(int warehouseStock) =>
            UpdateStock(StockLimit is { } limit ? Math.Min(warehouseStock, limit) : warehouseStock);

        public void UpdatePrice(decimal? price)
        {
            ValidatePrice(price);

            if (CurrentPrice == price) return;

            CurrentPrice = price;
            RegisterChange();
        }

        public void UpdateStock(int? stock)
        {
            ValidateStock(stock);

            if (CurrentStock == stock) return;

            CurrentStock = stock;
            RegisterChange();
        }

        public void MarkAsSynced(decimal? sentPrice, int? sentStock)
        {
            SentPrice = sentPrice;
            SentStock = sentStock;
            Status = HasPendingChanges ? ProductPlatformStatus.Pending : ProductPlatformStatus.Ok;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsError()
        {
            Status = ProductPlatformStatus.Error;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPending()
        {
            Status = ProductPlatformStatus.Pending;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            Status = ProductPlatformStatus.Pending;
            UpdatedAt = DateTime.UtcNow;
        }

        private void RegisterChange()
        {
            if (HasPendingChanges)
                Status = ProductPlatformStatus.Pending;
            else if (Status == ProductPlatformStatus.Pending)
                Status = ProductPlatformStatus.Ok;   // volvió a lo que ya estaba publicado

            LastUpdatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        private static void ValidatePrice(decimal? price)
        {
            if (price is < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
        }

        private static void ValidateStock(int? stock)
        {
            if (stock is < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }

    }
}