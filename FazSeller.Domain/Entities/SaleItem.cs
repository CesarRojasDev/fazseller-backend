using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class SaleItem : EntityBase
    {
        public long SaleId { get; private set; }
        public long ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }   // precio con IGV, tomado del producto
        public decimal LineTotal { get; private set; }
        public Product Product { get; private set; } = null!;

        private SaleItem() { }

        internal static SaleItem Create(long productId, int quantity, decimal unitPrice)
        {
            if (productId <= 0 || quantity <= 0 || unitPrice < 0)
                throw new ArgumentException("El detalle de venta es inválido.");

            return new SaleItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                LineTotal = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero),
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}