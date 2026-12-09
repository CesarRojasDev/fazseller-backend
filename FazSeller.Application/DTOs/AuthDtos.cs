
namespace FazSeller.Application.DTOs
{
    public record RegisterRequest(
         long CompanyId,
         string FirstName,
         string LastName,
         string Email,
         string Password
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