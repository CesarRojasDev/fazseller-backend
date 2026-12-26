namespace FazSeller.Domain.Enums
{
    public enum SkuFormat
    {
        PrefixNumber = 1,       // CEL-0001
        PrefixYearNumber = 2,   // CEL-26-0001
        PrefixBrandNumber = 3,  // CEL-SAM-0001, o CEL-0001 si el producto no tiene marca
        NumberOnly = 4          // 0001
    }
}
