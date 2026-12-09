namespace FazSeller.Application.DTOs
{
    public record CreatePlanRequest(
        string Name,
        string Code,
        decimal Price,
        int MaxPlatformAccounts,
        int MaxProductsPerUpdate,
        int MaxUsers,
        int MaxProducts,
        int MaxExecutionsPerDay,
        bool HasAutomaticSync = false,
        bool HasExcelImport = false
    );

    public record UpdatePlanRequest(
        string Name,
        decimal Price,
        int MaxPlatformAccounts,
        int MaxProductsPerUpdate,
        int MaxUsers,
        int MaxProducts,
        int MaxExecutionsPerDay,
        bool HasAutomaticSync,
        bool HasExcelImport
    );

    public record PlanResponse(
        long Id,
        string Name,
        string Code,
        decimal Price,
        int MaxPlatformAccounts,
        int MaxProductsPerUpdate,
        int MaxUsers,
        int MaxProducts,
        int MaxExecutionsPerDay,
        bool HasAutomaticSync,
        bool HasExcelImport,
        bool IsActive
    );
}