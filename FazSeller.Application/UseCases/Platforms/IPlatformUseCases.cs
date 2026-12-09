
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Platforms
{
    public interface IPlatformUseCases
    {
        Task<IReadOnlyList<PlatformResponse>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<PlatformResponse>> GetAllActiveAsync(CancellationToken ct = default);
        Task<PlatformResponse> GetByIdAsync(long id, CancellationToken ct = default);
        Task<PlatformResponse> GetByCodeAsync(string code, CancellationToken ct = default);

        Task<PlatformResponse> CreateAsync(CreatePlatformRequest request, CancellationToken ct = default);
        Task<PlatformResponse> UpdateAsync(long id, UpdatePlatformRequest request, CancellationToken ct = default);
        Task<PlatformResponse> DeactivateAsync(long id, CancellationToken ct = default);
        Task<PlatformResponse> ActivateAsync(long id, CancellationToken ct = default);
    }
}