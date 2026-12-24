using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly AppDbContext _db;

        public WarehouseRepository(AppDbContext db) => _db = db;

        public Task<List<Warehouse>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default) =>
            _db.Set<Warehouse>()
                .AsNoTracking()
                .Where(w => w.CompanyId == companyId && (includeInactive || w.IsActive))
                .OrderByDescending(w => w.IsDefault)
                    .ThenBy(w => w.Name)
                .ToListAsync(ct);

        public Task<Warehouse?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Set<Warehouse>().FirstOrDefaultAsync(w => w.Id == id && w.CompanyId == companyId, ct);

        public Task<Warehouse?> GetDefaultAsync(long companyId, CancellationToken ct = default) =>
            _db.Set<Warehouse>().FirstOrDefaultAsync(w => w.CompanyId == companyId && w.IsDefault, ct);

        public Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default) =>
            _db.Set<Warehouse>().AnyAsync(w => w.CompanyId == companyId
                && w.Name.ToLower() == name.ToLower()
                && (excludeId == null || w.Id != excludeId), ct);

        public void Add(Warehouse warehouse) => _db.Set<Warehouse>().Add(warehouse);
    }
}