using FazSeller.Domain.Enums;
namespace FazSeller.Application.DTOs
{
    public record CreatePlanRequest(
        string Code,
        string Name,
        decimal MonthlyPrice,
        decimal YearlyPrice,
        int MaxProducts,
        int MaxProductsPerUpdate,
        int MaxPlatformAccounts,
        int MaxUsers,
        int MaxExecutionsPerDay,
        int MaxCatalogsPerMonth,
        int MaxSalesPerMonth,
        bool HasAutomaticSync,
        bool HasBulkGeneration,
        bool HasInvoicing,
        bool HasPrioritySupport,
        FeatureTier ExcelImport,
        FeatureTier Templates,
        FeatureTier Customization,
        int? MaxProductsPerCatalog = null
    );

    public record UpdatePlanRequest(
        string Name,
        decimal MonthlyPrice,
        decimal YearlyPrice,
        int MaxProducts,
        int MaxProductsPerUpdate,
        int MaxPlatformAccounts,
        int MaxUsers,
        int MaxExecutionsPerDay,
        int MaxCatalogsPerMonth,
        int MaxSalesPerMonth,
        bool HasAutomaticSync,
        bool HasBulkGeneration,
        bool HasInvoicing,
        bool HasPrioritySupport,
        FeatureTier ExcelImport,
        FeatureTier Templates,
        FeatureTier Customization,
        int? MaxProductsPerCatalog = null
    );

    public record PlanResponse(
        long Id,
        string Code,
        string Name,
        decimal MonthlyPrice,
        decimal YearlyPrice,
        int MaxProducts,
        int MaxProductsPerUpdate,
        int MaxPlatformAccounts,
        int MaxUsers,
        int MaxExecutionsPerDay,
        int MaxCatalogsPerMonth,
        int MaxSalesPerMonth,
        bool HasAutomaticSync,
        bool HasBulkGeneration,
        bool HasInvoicing,
        bool HasPrioritySupport,
        FeatureTier ExcelImport,
        FeatureTier Templates,
        FeatureTier Customization,
        bool IsActive,
        int? MaxProductsPerCatalog = null
    );
}