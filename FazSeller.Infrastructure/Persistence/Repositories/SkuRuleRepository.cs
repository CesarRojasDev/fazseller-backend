using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class SkuRuleRepository : ISkuRuleRepository
    {
        private readonly AppDbContext _db;

        public SkuRuleRepository(AppDbContext db) => _db = db;

        public Task<SkuRule?> GetDefaultAsync(long companyId, CancellationToken ct = default) =>
            _db.SkuRules.FirstOrDefaultAsync(r => r.CompanyId == companyId && r.CategoryId == null, ct);

        public Task<SkuRule?> GetByCategoryAsync(long categoryId, long companyId, CancellationToken ct = default) =>
            _db.SkuRules.FirstOrDefaultAsync(r => r.CompanyId == companyId && r.CategoryId == categoryId, ct);

        public Task<bool> ExistsPrefixAsync(long companyId, string prefix, long excludeId, CancellationToken ct = default) =>
            _db.SkuRules.AnyAsync(r => r.CompanyId == companyId && r.Prefix == prefix && r.Id != excludeId, ct);

        public async Task<int> LockNextNumberAsync(long id, long companyId, CancellationToken ct = default)
        {
            var rule = _db.SkuRules.Where(r => r.Id == id && r.CompanyId == companyId);

            // El UPDATE no cambia el valor: solo toma el bloqueo de la fila en PostgreSQL
            await rule.ExecuteUpdateAsync(s => s.SetProperty(r => r.NextNumber, r => r.NextNumber), ct);
            return await rule.Select(r => r.NextNumber).SingleAsync(ct);
        }

        public Task SetNextNumberAsync(long id, long companyId, int nextNumber, CancellationToken ct = default) =>
            _db.SkuRules
                .Where(r => r.Id == id && r.CompanyId == companyId)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.NextNumber, nextNumber), ct);

        public void Add(SkuRule rule) => _db.SkuRules.Add(rule);
        public void Remove(SkuRule rule) => _db.SkuRules.Remove(rule);
    }
}
