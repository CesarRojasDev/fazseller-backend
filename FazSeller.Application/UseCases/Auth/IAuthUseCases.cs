
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Auth
{
    public interface IAuthUseCases
    {
        Task<MeResponse> GetMeAsync(long userId, CancellationToken ct = default);
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default);
        Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default);
    }
}
