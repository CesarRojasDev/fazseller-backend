using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class PlatformPricingRuleRepository : IPlatformPricingRuleRepository
    {
        private readonly AppDbContext _db;

        public PlatformPricingRuleRepository(AppDbContext db) => _db = db;

        public Task<List<PlatformPricingRule>> GetByAccountsAsync(
            long companyId, IReadOnlyCollection<long> platformAccountIds, CancellationToken ct = default) =>
            _db.PlatformPricingRules
                .Include(r => r.Category)
                .Where(r => r.CompanyId == companyId && platformAccountIds.Contains(r.PlatformAccountId))
                .ToListAsync(ct);

        public void Add(PlatformPricingRule rule) => _db.PlatformPricingRules.Add(rule);
        public void Remove(PlatformPricingRule rule) => _db.PlatformPricingRules.Remove(rule);
    }
}
