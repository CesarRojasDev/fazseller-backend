

using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Users
{
    public interface IUserUseCases
    {
        Task ChangePasswordAsync(long userId, ChangePasswordRequest request);
        Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default);
    }
}