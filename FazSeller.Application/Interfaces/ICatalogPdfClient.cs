namespace FazSeller.Application.Interfaces
{
    // Servicio externo que dibuja el PDF (fazseller-pdf)
    public interface ICatalogPdfClient
    {
        Task<byte[]> GenerateAsync(CatalogPdfDocument document, CancellationToken ct = default);
    }

    public record CatalogPdfDocument(
        string TemplateCode,
        string Title,
        string? Subtitle,
        string CompanyName,
        string? CompanyLogo,
        string? ContactPhone,
        string? ContactEmail,
        string? Website,
        string? PrimaryColor,
        string? SecondaryColor,
        string? AccentColor,
        string? BackgroundImage,
        string Currency,
        bool ShowPrices,
        bool ShowBranding,
        IReadOnlyList<CatalogPdfProduct> Products);

    // Price sin valor se muestra como "Consultar". Category organiza el catálogo por secciones.
    public record CatalogPdfProduct(
        string Name, string? Description, decimal? Price, string? Sku, string? Category, string? ImageUrl);
}
