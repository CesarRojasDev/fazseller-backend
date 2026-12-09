
namespace FazSeller.Application.DTOs
{
    public record CreatePlatformAccountRequest(long CompanyId, long PlatformId, string Name, string? Credentials);

    public record UpdatePlatformAccountCredentialsRequest(string Credentials);

    public record RenamePlatformAccountRequest(string Name);

    public record PlatformAccountResponse(
        long Id,
        string Name,
        bool HasCredentials,
        CompanyResponse Company,
        PlatformResponse Platform,
        bool IsActive
    );
}