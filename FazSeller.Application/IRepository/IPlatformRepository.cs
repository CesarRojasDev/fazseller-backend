
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IPlatformRepository
    {
        Task<IReadOnlyList<Platform>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Platform>> GetAllActiveAsync(CancellationToken ct = default);
        Task<Platform?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<Platform?> GetByCodeAsync(string code, CancellationToken ct = default);
        Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);

        void Add(Platform platform);
        void Update(Platform platform);
    }
}