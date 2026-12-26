namespace FazSeller.Domain.Entities
{
    public class CatalogProduct
    {
        public long CatalogId { get; private set; }
        public long ProductId { get; private set; }
        public int Position { get; private set; }
        public Product Product { get; private set; } = null!;

        private CatalogProduct() { }

        internal static CatalogProduct Create(long productId, int position) =>
            new() { ProductId = productId, Position = position };

        internal void MoveTo(int position) => Position = position;
    }
}
