
using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Product : EntityBase
    {
        public long CompanyId { get; private set; }
        public string Sku { get; private set; } = string.Empty;
        public string? Name { get; private set; }
        public string? Description { get; private set; }
        public decimal? Price { get; private set; }
        public decimal? Cost { get; private set; }
        public int? Stock { get; private set; }
        public string? ImageUrl { get; private set; }
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;
        public ICollection<ProductPlatform> ProductPlatforms { get; private set; } = new List<ProductPlatform>();

        private Product() { }

        private Product(long companyId, string sku, string? name, string? description)
        {
            CompanyId = companyId;
            Sku = sku;
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        public static Product Create(long companyId, string sku, string? name = null, string? description = null)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("El SKU es obligatorio.");

            return new Product(companyId, sku.Trim(), name?.Trim(), description?.Trim());
        }

        public void Rename(string? name)
        {
            Name = name?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeSku(string? sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("El SKU es obligatorio.");
            Sku = sku.Trim();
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
            UpdatedAt = DateTime.UtcNow;
        }
    }
}