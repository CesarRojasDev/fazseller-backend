
using FazSeller.Application.DTOs;

namespace FazSeller.Application.UseCases.Subscriptions
{
    public interface ISubscriptionUseCases
    {
        Task<IReadOnlyList<SubscriptionResponse>> GetByCompanyAsync(long companyId, CancellationToken ct = default);
        Task<SubscriptionUsageResponse> GetUsageAsync(long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<SubscriptionResponse>> GetAllAsync(CancellationToken ct = default);
        Task<SubscriptionResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<SubscriptionResponse?> GetActiveByCompanyAsync(long companyId, CancellationToken ct = default);
        Task<SubscriptionResponse> CreateAsync(long companyId, CreateSubscriptionRequest request, CancellationToken ct = default);
        Task<SubscriptionResponse> ChangePlanAsync(long id, long companyId, ChangeSubscriptionPlanRequest request, CancellationToken ct = default);
        Task CancelAsync(long id, long companyId, CancellationToken ct = default);
        Task ActivateAsync(long id, long companyId, CancellationToken ct = default);
    }
}