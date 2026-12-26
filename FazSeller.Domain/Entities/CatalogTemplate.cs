using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Plantillas disponibles. El diseño de cada una vive en fazseller-pdf con el mismo código,
    // por eso se definen aquí y no en la base de datos.
    public sealed record CatalogTemplate(string Code, string Name, string Description, FeatureTier RequiredTier)
    {
        public static readonly IReadOnlyList<CatalogTemplate> All =
        [
            new("classic", "Clásica", "Banner de portada, cuatro productos por fila y contraportada.", FeatureTier.Basic),
            new("price-list", "Lista de precios", "Listado compacto por categoría, ideal para venta mayorista.", FeatureTier.Basic),
            new("showcase", "Vitrina", "Fotos grandes, con cuatro productos por página.", FeatureTier.Standard),
            new("editorial", "Editorial", "Estilo revista, con índice y tres productos por página.", FeatureTier.Full)
        ];

        public static CatalogTemplate? Find(string? code) =>
            All.FirstOrDefault(t => string.Equals(t.Code, code?.Trim(), StringComparison.OrdinalIgnoreCase));

        public bool IsAvailableFor(Plan plan) => plan.Templates >= RequiredTier;
    }
}
