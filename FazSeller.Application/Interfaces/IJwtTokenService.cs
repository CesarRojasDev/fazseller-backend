
using FazSeller.Domain.Entities;

namespace FazSeller.Application.Interfaces
{
    public record AccessToken(string Token, DateTime ExpiresAt);

    public interface IJwtTokenService
    {
        AccessToken GenerateToken(User user, Guid sessionId);
    }
}