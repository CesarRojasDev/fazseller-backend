using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IPlatformPricingRuleRepository
    {
        // Con tracking y categoría: regla general y reglas por categoría de las cuentas indicadas
        Task<List<PlatformPricingRule>> GetByAccountsAsync(
            long companyId, IReadOnlyCollection<long> platformAccountIds, CancellationToken ct = default);

        void Add(PlatformPricingRule rule);
        void Remove(PlatformPricingRule rule);
    }
}
