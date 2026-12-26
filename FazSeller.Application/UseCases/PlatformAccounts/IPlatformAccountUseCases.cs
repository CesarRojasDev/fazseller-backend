using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.PlatformAccounts
{
    public interface IPlatformAccountUseCases
    {
        Task<IReadOnlyList<PlatformAccountResponse>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        Task<PlatformAccountResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<PlatformAccountResponse> CreateAsync(long companyId, CreatePlatformAccountRequest request, CancellationToken ct = default);
        Task<PlatformAccountResponse> UpdateCredentialsAsync(long id, long companyId, UpdatePlatformAccountCredentialsRequest request, CancellationToken ct = default);
        Task<PlatformAccountResponse> RenameAsync(long id, long companyId, RenamePlatformAccountRequest request, CancellationToken ct = default);
        Task<PlatformAccountResponse> UpdateSettingsAsync(long id, long companyId, UpdatePlatformAccountSettingsRequest request, CancellationToken ct = default);
        Task DeactivateAsync(long id, long companyId, CancellationToken ct = default);
        Task ActivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}