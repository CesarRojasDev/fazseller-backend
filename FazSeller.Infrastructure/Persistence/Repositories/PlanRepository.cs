using Microsoft.EntityFrameworkCore;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _db;

        public PlanRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Plan plan)
        {
            _db.Plans.Add(plan);
        }

        public async Task<Plan?> GetActiveByCodeAsync(string code, CancellationToken ct = default)
        {
            // No AsNoTracking: EF would try to INSERT the plan again
            return await _db.Plans.FirstOrDefaultAsync(p => p.Code == code && p.IsActive, ct);
        }

        public async Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        {
            return await _db.Plans.AnyAsync(x => x.Code == code, ct);
        }

        public async Task<IReadOnlyList<Plan>> GetAllActiveAsync(CancellationToken ct = default)
        {
            return await _db.Plans
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Plans
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Plan?> GetByCodeAsync(string code, CancellationToken ct = default)
        {
            return await _db.Plans.FirstOrDefaultAsync(x => x.Code == code, ct);
        }

        public async Task<Plan?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.Plans.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public void Update(Plan plan)
        {
            _db.Plans.Update(plan);
        }
    }
}