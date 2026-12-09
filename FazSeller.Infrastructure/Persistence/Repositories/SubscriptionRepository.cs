
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _db;

        public SubscriptionRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Subscription?> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            return _db.Subscriptions
                        .Include(s => s.Company)
                        .Include(s => s.Plan)
                        .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);
        }

        public Task<Subscription?> GetActiveByCompanyIdAsync(long companyId, CancellationToken ct = default)
        {
            return _db.Subscriptions
                        .Include(s => s.Company)
                        .Include(s => s.Plan)
                        .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Status == SubscriptionStatus.Active, ct);
        }

        public async Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Subscriptions
                                .AsNoTracking()
                                .Include(s => s.Company)
                                .Include(s => s.Plan)
                                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Subscription>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default)
        {
            return await _db.Subscriptions
                                .AsNoTracking()
                                .Include(s => s.Company)
                                .Include(s => s.Plan)
                                .Where(s => s.CompanyId == companyId)
                                .ToListAsync(ct);
        }

        public void Add(Subscription subscription)
        {
            _db.Subscriptions.Add(subscription);
        }

        public void Update(Subscription subscription)
        {
            _db.Subscriptions.Update(subscription);
        }
    }
}