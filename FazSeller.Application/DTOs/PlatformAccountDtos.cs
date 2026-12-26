
using FazSeller.Domain.Enums;

namespace FazSeller.Application.DTOs
{
    public record CreatePlatformAccountRequest(long CompanyId, long PlatformId, string Name, string? Credentials);

    public record UpdatePlatformAccountCredentialsRequest(string Credentials);

    public record RenamePlatformAccountRequest(string Name);

    // Reemplaza toda la configuración de venta de la cuenta. Sin WarehouseId usa el almacén principal.
    public record UpdatePlatformAccountSettingsRequest(
        string? SellerRuc = null,
        string? SellerLegalName = null,
        long? WarehouseId = null,
        decimal FixedCost = 0,
        PriceRounding PriceRounding = PriceRounding.None);

    public record PlatformAccountResponse(
        long Id,
        string Name,
        bool HasCredentials,
        CompanyResponse Company,
        PlatformResponse Platform,
        bool IsActive,
        string? SellerRuc,
        string? SellerLegalName,
        long? WarehouseId,
        decimal FixedCost,
        PriceRounding PriceRounding
    );
}