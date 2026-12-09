using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class ProductPlatform : EntityBase
    {
        public long ProductId { get; private set; }
        public long PlatformAccountId { get; private set; }
        public string? PlatformSku { get; private set; }
        public decimal? CurrentPrice { get; private set; }
        public int? CurrentStock { get; private set; }
        public decimal? SentPrice { get; private set; }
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
            int? currentStock)
        {
            ProductId = productId;
            PlatformAccountId = platformAccountId;
            PlatformSku = platformSku;
            CurrentPrice = currentPrice;
            CurrentStock = currentStock;
            LastUpdatedAt = DateTime.UtcNow;
            CreatedAt = DateTime.UtcNow;
        }

        public static ProductPlatform Create(
            long productId,
            long platformAccountId,
            string? platformSku = null,
            decimal? currentPrice = null,
            int? currentStock = null)
        {
            if (productId <= 0)
                throw new ArgumentException("El ProductId es inválido.");

            if (platformAccountId <= 0)
                throw new ArgumentException("El PlatformAccountId es inválido.");

            ValidatePrice(currentPrice);
            ValidateStock(currentStock);

            return new ProductPlatform(
                productId,
                platformAccountId,
                platformSku?.Trim(),
                currentPrice,
                currentStock);
        }

        public void ChangePlatformSku(string? platformSku)
        {
            PlatformSku = platformSku?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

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

        public void UpdatePriceAndStock(decimal? price, int? stock)
        {
            ValidatePrice(price);
            ValidateStock(stock);

            CurrentPrice = price;
            CurrentStock = stock;
            RegisterChange();
        }

        public void MarkAsSynced(decimal? sentPrice, int? sentStock)
        {
            SentPrice = sentPrice;
            SentStock = sentStock;
            Status = ProductPlatformStatus.Ok;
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