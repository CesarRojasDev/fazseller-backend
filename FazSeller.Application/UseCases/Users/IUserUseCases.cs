using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Users
{
    public interface IUserUseCases
    {
        Task<UserResponse> CreateAsync(long companyId, CreateUserRequest request, CancellationToken ct = default);
        Task ChangePasswordAsync(long userId, Guid? currentSessionId, ChangePasswordRequest request, CancellationToken ct = default);
        Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<UserResponse>> GetByCompanyAsync(long companyId, CancellationToken ct = default);
        Task<UserResponse> UpdateAsync(long id, long? companyId, bool canEditOwner, UpdateUserRequest request, CancellationToken ct = default);
        Task DeactivateAsync(long id, long? companyId, bool canEditOwner, long currentUserId, CancellationToken ct = default);
        Task ActivateAsync(long id, long? companyId, bool canEditOwner, CancellationToken ct = default);
        Task<UserResponse> ChangeRoleAsync(long id, long? companyId, ChangeRoleRequest request, CancellationToken ct = default);
    }
}