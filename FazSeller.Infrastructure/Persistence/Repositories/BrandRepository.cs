using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly AppDbContext _db;

        public BrandRepository(AppDbContext db) => _db = db;

        public Task<List<Brand>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default) =>
            _db.Brands
                .AsNoTracking()
                .Where(b => b.CompanyId == companyId && (includeInactive || b.IsActive))
                .OrderBy(b => b.Name)
                .ToListAsync(ct);

        public Task<Brand?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Brands.FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId, ct);

        public Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default) =>
            _db.Brands.AnyAsync(b => b.CompanyId == companyId
                && b.Name.ToLower() == name.ToLower()
                && (excludeId == null || b.Id != excludeId), ct);

        public Task<HashSet<string>> GetCodesAsync(long companyId, long? excludeId, CancellationToken ct = default) =>
            _db.Brands
                .Where(b => b.CompanyId == companyId && (excludeId == null || b.Id != excludeId))
                .Select(b => b.Code)
                .ToHashSetAsync(ct);

        public void Add(Brand brand) => _db.Brands.Add(brand);
    }
}
