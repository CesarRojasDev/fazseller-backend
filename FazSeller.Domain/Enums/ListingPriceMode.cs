namespace FazSeller.Domain.Enums
{
    public enum ListingPriceMode
    {
        Fixed = 1,      // lo escribe el usuario y nunca se recalcula
        Automatic = 2   // se calcula con el costo, la comisión y el margen
    }
}
