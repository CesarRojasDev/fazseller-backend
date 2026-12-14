
namespace FazSeller.Application.DTOs
{
    public record RegisterRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string? BusinessName = null   // no CompanyId, no Role
    );
    public record LoginRequest(string Email, string Password);

    public record AuthResponse(
       string Token,
       long UserId,
       string FirstName,
       string LastName,
       string Email,
       string Role
   );
}