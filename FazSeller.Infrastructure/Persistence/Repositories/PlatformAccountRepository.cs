
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class PlatformAccountRepository : IPlatformAccountRepository
    {
        private readonly AppDbContext _db;

        public PlatformAccountRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<PlatformAccount?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.PlatformAccounts
                .Include(pa => pa.Platform)
                .Include(c => c.Company)
                .FirstOrDefaultAsync(pa => pa.Id == id && pa.CompanyId == companyId, ct);

        public async Task<IReadOnlyList<PlatformAccount>> GetAllAsync(CancellationToken ct = default) =>
            await _db.PlatformAccounts
                .AsNoTracking()
                .Include(pa => pa.Platform)
                .Include(c => c.Company)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<PlatformAccount>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default) =>
            await _db.PlatformAccounts
                .AsNoTracking()
                .Include(pa => pa.Platform)
                .Include(c => c.Company)
                .Where(pa => pa.CompanyId == companyId)
                .ToListAsync(ct);

        public Task<int> CountActiveByCompanyIdAsync(long companyId, CancellationToken ct = default) =>
            _db.PlatformAccounts
                .CountAsync(pa => pa.CompanyId == companyId && pa.IsActive, ct);

        public void Add(PlatformAccount platformAccount) => _db.PlatformAccounts.Add(platformAccount);
        public void Update(PlatformAccount platformAccount) => _db.PlatformAccounts.Update(platformAccount);
    }
}