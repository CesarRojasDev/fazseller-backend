using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class ProductStock : EntityBase
    {
        public long ProductId { get; private set; }
        public long WarehouseId { get; private set; }
        public int Quantity { get; private set; }
        public Warehouse Warehouse { get; private set; } = null!;
        private ProductStock() { }

        internal static ProductStock Create(long warehouseId) =>
            new() { WarehouseId = warehouseId, CreatedAt = DateTime.UtcNow };

        internal void Change(int quantity)
        {
            Quantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}