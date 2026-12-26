using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public sealed record CatalogSpecification
    {
        public string Name { get; init; } = string.Empty;
        public string TemplateCode { get; init; } = string.Empty;

        // Contenido
        public string Title { get; init; } = string.Empty;
        public string? Subtitle { get; init; }
        public string? ContactPhone { get; init; }
        public string? ContactEmail { get; init; }
        public string? Website { get; init; }
        public bool ShowPrices { get; init; } = true;
        public bool ShowSku { get; init; } = true;
        public bool ShowDescription { get; init; } = true;

        // Personalización (según el plan)
        public string? PrimaryColor { get; init; }
        public string? SecondaryColor { get; init; }
        public string? AccentColor { get; init; }
        public string? BackgroundImageUrl { get; init; }

        // Productos
        public CatalogSelection Selection { get; init; } = CatalogSelection.AllProducts;
        public bool OnlyInStock { get; init; }
        public IReadOnlyList<long> CategoryIds { get; init; } = [];
        public IReadOnlyList<long> ProductIds { get; init; } = [];   // en el orden del catálogo
    }
}
