
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Planes
{
    public interface IPlanUseCases
    {
        Task<IReadOnlyList<PlanResponse>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<PlanResponse>> GetAllActiveAsync(CancellationToken ct = default);
        Task<PlanResponse> GetByIdAsync(long id, CancellationToken ct = default);
        Task<PlanResponse> GetByCodeAsync(string code, CancellationToken ct = default);

        Task<PlanResponse> CreateAsync(CreatePlanRequest request, CancellationToken ct = default);
        Task<PlanResponse> UpdateAsync(long id, UpdatePlanRequest request, CancellationToken ct = default);
        Task<PlanResponse> DeactivateAsync(long id, CancellationToken ct = default);
        Task<PlanResponse> ActivateAsync(long id, CancellationToken ct = default);
    }
}