
namespace FazSeller.Application.DTOs
{
    public record MeResponse(
        long UserId, string FirstName, string LastName, string Email, string Role,
        long CompanyId, string CompanyName,
        string PlanCode, string PlanName, int ProductLimit,
        string FiscalStatus, bool CanInvoice);

    public record RegisterRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string? BusinessName = null   // no CompanyId, no Role
    );
    public record LoginRequest(string Email, string Password);
    public record RefreshTokenRequest(string RefreshToken);

    public record AuthResponse(
       string Token,
       long UserId,
       string FirstName,
       string LastName,
       string Email,
       string Role,
       DateTime TokenExpiresAt,
       string RefreshToken,
       DateTime RefreshTokenExpiresAt
   );
}