
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ICompanyRepository
    {
        Task<IReadOnlyList<Company>> GetAllAsync(CancellationToken ct = default);
        Task<Company?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<Company?> GetByRucAsync(string ruc, CancellationToken ct = default);
        Task<bool> ExistsByRucAsync(string ruc, CancellationToken ct = default);
        void Add(Company company);
        void Update(Company company);
    }
}