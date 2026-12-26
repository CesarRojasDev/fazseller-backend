using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // CAMBIO: de "internal" a "public" para que Application pueda usarlo.
    public sealed record PlanSpecification
    {
        public string Name { get; init; } = string.Empty;
        public decimal MonthlyPrice { get; init; }
        public decimal YearlyPrice { get; init; }   // total por año, no por mes

        // Límites
        public int MaxProducts { get; init; }
        public int MaxProductsPerUpdate { get; init; }
        public int MaxPlatformAccounts { get; init; }
        public int MaxUsers { get; init; }          // incluye al Owner
        public int MaxExecutionsPerDay { get; init; }
        public int MaxCatalogsPerMonth { get; init; }
        public int MaxSalesPerMonth { get; init; }
        public int? MaxProductsPerCatalog { get; init; }   // null = solo el tope técnico

        // Características
        public bool HasAutomaticSync { get; init; }
        public bool HasBulkGeneration { get; init; }
        public bool HasInvoicing { get; init; }
        public bool HasPrioritySupport { get; init; }
        public FeatureTier ExcelImport { get; init; } = FeatureTier.None;
        public FeatureTier Templates { get; init; } = FeatureTier.Basic;
        public FeatureTier Customization { get; init; } = FeatureTier.None;
    }
}