
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ISubscriptionRepository
    {
        Task<Subscription?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<Subscription?> GetActiveByCompanyIdAsync(long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Subscription>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        void Add(Subscription subscription);
        void Update(Subscription subscription);
    }
}