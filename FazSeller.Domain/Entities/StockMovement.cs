using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class StockMovement : EntityBase
    {
        public long CompanyId { get; private set; }
        public long ProductId { get; private set; }
        public long WarehouseId { get; private set; }  // almacén donde entra o sale
        public StockMovementType Type { get; private set; }
        public int Quantity { get; private set; }      // + entrada, - salida
        public int StockAfter { get; private set; }    // stock total del producto
        public long ReferenceId { get; private set; }  // Id de compra o venta
        public Product Product { get; private set; } = null!;

        private StockMovement() { }

        internal static StockMovement Create(Product product, int quantity,
            StockMovementType type, long referenceId, long warehouseId) => new()
            {
                CompanyId = product.CompanyId,
                Product = product,
                WarehouseId = warehouseId,
                Quantity = quantity,
                StockAfter = product.Stock,
                Type = type,
                ReferenceId = referenceId,
                CreatedAt = DateTime.UtcNow
            };
    }
}