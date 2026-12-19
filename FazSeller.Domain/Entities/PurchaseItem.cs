using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class PurchaseItem : EntityBase
    {
        public long PurchaseId { get; private set; }
        public long ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitCost { get; private set; }
        public Product Product { get; private set; } = null!;

        private PurchaseItem() { }

        internal static PurchaseItem Create(long productId, int quantity, decimal unitCost)
        {
            if (productId <= 0 || quantity <= 0 || unitCost < 0)
                throw new ArgumentException("El detalle de compra es inválido.");

            return new PurchaseItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitCost = unitCost,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}