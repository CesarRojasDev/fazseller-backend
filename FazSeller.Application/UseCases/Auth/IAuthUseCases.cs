
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Auth
{
    public interface IAuthUseCases
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}
