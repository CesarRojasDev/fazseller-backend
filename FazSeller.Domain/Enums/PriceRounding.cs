namespace FazSeller.Domain.Enums
{
    // Siempre hacia arriba, para no reducir el margen
    public enum PriceRounding
    {
        None = 1,
        WholeUnit = 2,   // 169.23 -> 170.00
        EndingIn90 = 3   // 169.23 -> 169.90
    }
}
