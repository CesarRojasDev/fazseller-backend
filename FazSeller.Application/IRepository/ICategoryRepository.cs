using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default);
        Task<Category?> GetByIdAsync(long id, long companyId, CancellationToken ct = default);

        // Bloquea la fila hasta que termine la transacción, para no perder cambios simultáneos
        Task<Category?> GetByIdForUpdateAsync(long id, long companyId, CancellationToken ct = default);
        Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default);
        void Add(Category category);
    }
}
