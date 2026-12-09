
using FazSeller.Domain.Entities;

namespace FazSeller.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}