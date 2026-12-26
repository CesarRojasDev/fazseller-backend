using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IBrandRepository
    {
        Task<List<Brand>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<Brand?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);
        Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default);
        Task<HashSet<string>> GetCodesAsync(long companyId, long? excludeId, CancellationToken ct = default);
        void Add(Brand brand);
    }
}
