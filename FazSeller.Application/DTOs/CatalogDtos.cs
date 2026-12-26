using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record SaveCatalogRequest(
        string Name,
        string TemplateCode,
        string Title,
        string? Subtitle = null,
        string? ContactPhone = null,
        string? ContactEmail = null,
        string? Website = null,
        bool ShowPrices = true,
        bool ShowSku = true,
        bool ShowDescription = true,
        string? PrimaryColor = null,
        string? SecondaryColor = null,
        string? AccentColor = null,
        string? BackgroundImageUrl = null,
        CatalogSelection Selection = CatalogSelection.AllProducts,
        bool OnlyInStock = false,
        List<long>? CategoryIds = null,
        List<long>? ProductIds = null);

    public record CatalogResponse(
        long Id,
        string Name,
        string TemplateCode,
        string Title,
        string? Subtitle,
        string? ContactPhone,
        string? ContactEmail,
        string? Website,
        bool ShowPrices,
        bool ShowSku,
        bool ShowDescription,
        string? PrimaryColor,
        string? SecondaryColor,
        string? AccentColor,
        string? BackgroundImageUrl,
        CatalogSelection Selection,
        bool OnlyInStock,
        List<long> CategoryIds,
        List<long> ProductIds,
        DateTime CreatedAt,
        DateTime? UpdatedAt);

    // RequiredTier sirve para mostrar qué planes habilitan una plantilla bloqueada
    public record CatalogTemplateResponse(
        string Code, string Name, string Description, FeatureTier RequiredTier, bool IsAvailable);

    public record CatalogUsageResponse(
        int UsedThisMonth,
        int MaxPerMonth,
        int MaxProductsPerCatalog,
        bool CanCustomizeColors,
        bool CanCustomizeCover,
        bool CanRemoveBranding);

    public record CatalogGenerationResponse(
        long Id,
        string TemplateCode,
        int ProductCount,
        CatalogGenerationStatus Status,
        DateTime CreatedAt,
        DateTime? FinishedAt,
        string? Error);

    public record CatalogFileResponse(byte[] Content, string FileName);
}
