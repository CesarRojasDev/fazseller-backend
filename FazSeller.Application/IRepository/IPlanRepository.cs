
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IPlanRepository
    {
        Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Plan>> GetAllActiveAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<Plan?> GetByCodeAsync(string code, CancellationToken ct = default);
        Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
        Task<Plan?> GetActiveByCodeAsync(string code, CancellationToken ct = default);
        void Add(Plan plan);
        void Update(Plan plan);
    }
}