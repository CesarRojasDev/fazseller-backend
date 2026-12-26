namespace FazSeller.Domain.Entities
{
    public class CatalogCategory
    {
        public long CatalogId { get; private set; }
        public long CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        private CatalogCategory() { }

        internal static CatalogCategory Create(long categoryId) => new() { CategoryId = categoryId };
    }
}
