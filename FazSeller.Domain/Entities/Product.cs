using System.Text.Json;
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Product : EntityBase
    {
        public long CompanyId { get; private set; }
        public long CategoryId { get; private set; }
        public long? BrandId { get; private set; }
        public string Sku { get; private set; } = string.Empty;
        public string? Name { get; private set; }
        public string? Description { get; private set; }
        public decimal? Price { get; private set; }
        public decimal? Cost { get; private set; }
        public int Stock { get; private set; }   // total de todos los almacenes
        public string? ImageUrl { get; private set; }
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;
        public Category Category { get; private set; } = null!;
        public Brand? Brand { get; private set; }

        // jsonb: { "color": "Negro", "pantalla": 6.5 }. La categoría define qué claves se muestran.
        public IReadOnlyDictionary<string, JsonElement> Attributes { get; private set; } =
            new Dictionary<string, JsonElement>();
        public ICollection<ProductPlatform> ProductPlatforms { get; private set; } = new List<ProductPlatform>();

        private readonly List<ProductStock> _stocks = new();
        public IReadOnlyCollection<ProductStock> Stocks => _stocks; // cargar con Include

        private Product() { }

        private Product(long companyId, long categoryId, string sku, string? name, string? description)
        {
            CompanyId = companyId;
            CategoryId = categoryId;
            Sku = sku;
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        public static Product Create(long companyId, long categoryId, string sku, string? name = null,
          string? description = null, decimal? price = null, decimal? cost = null,
          string? imageUrl = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (categoryId <= 0) throw new ArgumentException("La categoría es obligatoria.");
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("El SKU es obligatorio.");
            if (price < 0) throw new ArgumentException("El precio es inválido.");
            if (cost < 0) throw new ArgumentException("El costo es inválido.");

            return new Product(companyId, categoryId, sku.Trim(), name?.Trim(), description?.Trim())
            {
                Price = price,
                Cost = cost,
                ImageUrl = imageUrl?.Trim()
            };
        }
        public void Update(string sku, string? name, string? description,
            decimal price, decimal? cost, string? imageUrl, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("El SKU es obligatorio.");
            if (price < 0) throw new ArgumentException("El precio es inválido.");
            if (cost < 0) throw new ArgumentException("El costo es inválido.");

            Sku = sku.Trim();
            Name = name?.Trim();
            Description = description?.Trim();
            Price = price;
            Cost = cost;
            ImageUrl = imageUrl?.Trim();
            IsActive = isActive;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangePrice(decimal price)
        {
            if (price < 0) throw new ArgumentException("El precio es inválido.");
            Price = price;
            UpdatedAt = DateTime.UtcNow;
        }

        public StockMovement ReceivePurchase(int quantity, decimal unitCost, long purchaseId, long warehouseId)
        {
            if (quantity <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");
            if (unitCost < 0) throw new ArgumentException("El costo es inválido.");

            // Costo promedio ponderado (global, no por almacén)
            Cost = Stock <= 0 || Cost is null
                ? unitCost
                : (Stock * Cost.Value + quantity * unitCost) / (Stock + quantity);

            return AddStock(quantity, StockMovementType.Purchase, purchaseId, warehouseId);
        }

        public StockMovement AddStock(int quantity, StockMovementType type, long referenceId, long warehouseId)
        {
            if (quantity <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");
            if (warehouseId <= 0) throw new ArgumentException("El almacén es inválido.");

            var stock = _stocks.FirstOrDefault(s => s.WarehouseId == warehouseId);
            if (stock is null)
            {
                stock = ProductStock.Create(warehouseId);
                _stocks.Add(stock);
            }

            stock.Change(quantity);
            Stock += quantity;
            UpdatedAt = DateTime.UtcNow;
            return StockMovement.Create(this, quantity, type, referenceId, warehouseId);
        }

        public StockMovement RemoveStock(int quantity, StockMovementType type, long referenceId, long warehouseId)
        {
            if (quantity <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");

            var stock = _stocks.FirstOrDefault(s => s.WarehouseId == warehouseId);
            if (stock is null || quantity > stock.Quantity)
                throw new InvalidOperationException($"Stock insuficiente para {Sku} en este almacén.");

            stock.Change(-quantity);
            Stock -= quantity;
            UpdatedAt = DateTime.UtcNow;
            return StockMovement.Create(this, -quantity, type, referenceId, warehouseId);
        }

        public void Rename(string? name)
        {
            Name = name?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        // No cambia el SKU: puede estar en etiquetas o marketplaces
        public void ChangeCategory(long categoryId)
        {
            if (categoryId <= 0) throw new ArgumentException("La categoría es obligatoria.");
            CategoryId = categoryId;
            UpdatedAt = DateTime.UtcNow;
        }

        // No cambia el SKU, igual que la categoría
        public void ChangeBrand(long? brandId)
        {
            if (brandId <= 0) throw new ArgumentException("La marca es inválida.");
            BrandId = brandId;
            UpdatedAt = DateTime.UtcNow;
        }

        // Reemplaza los valores que define la categoría. Los de atributos que ya no existen se conservan.
        public void SetAttributes(Category category, IReadOnlyDictionary<string, JsonElement> values)
        {
            var unknown = values.Keys.FirstOrDefault(key => category.Attributes.All(a => a.Key != key));
            if (unknown is not null)
                throw new ArgumentException($"La categoría '{category.Name}' no tiene el atributo '{unknown}'.");

            var result = Attributes
                .Where(a => category.Attributes.All(d => d.Key != a.Key))
                .ToDictionary(a => a.Key, a => a.Value);

            foreach (var attribute in category.Attributes)
            {
                JsonElement? current = Attributes.TryGetValue(attribute.Key, out var saved) ? saved : null;
                if (values.TryGetValue(attribute.Key, out var value)
                    && attribute.Normalize(value, current) is { } normalized)
                    result[attribute.Key] = normalized;
            }

            Attributes = result;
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