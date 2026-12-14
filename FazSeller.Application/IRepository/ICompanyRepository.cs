
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ICompanyRepository
    {
        void Add(Company company);
        void Update(Company company);
        Task<Company?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<Company?> GetByRucAsync(string ruc, CancellationToken ct = default);
        Task<bool> ExistsByRucAsync(string ruc, long? excludeCompanyId = null, CancellationToken ct = default);
        Task<IReadOnlyList<Company>> GetAllAsync(CancellationToken ct = default);
    }
}