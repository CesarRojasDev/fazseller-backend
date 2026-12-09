
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IPlatformAccountRepository
    {
        Task<PlatformAccount?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<IReadOnlyList<PlatformAccount>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<PlatformAccount>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        Task<int> CountActiveByCompanyIdAsync(long companyId, CancellationToken ct = default);
        void Add(PlatformAccount platformAccount);
        void Update(PlatformAccount platformAccount);
    }
}