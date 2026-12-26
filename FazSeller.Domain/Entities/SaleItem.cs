using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class SaleItem : EntityBase
    {
        public long SaleId { get; private set; }
        public long ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }   // precio con IGV, tomado del producto o de su publicación
        public decimal LineTotal { get; private set; }
        public decimal? UnitCost { get; private set; }           // costo al momento de vender; null = sin costo registrado
        public decimal? CommissionPercent { get; private set; }  // comisión de la plataforma; null = tienda o sin regla
        public Product Product { get; private set; } = null!;

        private SaleItem() { }

        internal static SaleItem Create(long productId, int quantity, decimal unitPrice,
            decimal? unitCost = null, decimal? commissionPercent = null)
        {
            if (productId <= 0 || quantity <= 0 || unitPrice < 0)
                throw new ArgumentException("El detalle de venta es inválido.");

            return new SaleItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                LineTotal = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero),
                UnitCost = unitCost > 0 ? unitCost : null,
                CommissionPercent = commissionPercent,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}