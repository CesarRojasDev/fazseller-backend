using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface ISkuRuleRepository
    {
        Task<SkuRule?> GetDefaultAsync(long companyId, CancellationToken ct = default);
        Task<SkuRule?> GetByCategoryAsync(long categoryId, long companyId, CancellationToken ct = default);
        Task<bool> ExistsPrefixAsync(long companyId, string prefix, long excludeId, CancellationToken ct = default);

        // Bloquea la regla hasta que termine la transacción y devuelve su próximo número:
        // un segundo registro simultáneo espera aquí y recibe el número siguiente.
        Task<int> LockNextNumberAsync(long id, long companyId, CancellationToken ct = default);
        Task SetNextNumberAsync(long id, long companyId, int nextNumber, CancellationToken ct = default);

        void Add(SkuRule rule);
        void Remove(SkuRule rule);
    }
}
