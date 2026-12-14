
using Microsoft.EntityFrameworkCore;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _db;

        public CompanyRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Company company)
        {
            _db.Companies.Add(company);
        }

        public async Task<bool> ExistsByRucAsync(string ruc, long? excludeCompanyId = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(ruc))
                return false;

            ruc = ruc.Trim();

            return await _db.Companies.AnyAsync(
                x => x.Ruc == ruc && (excludeCompanyId == null || x.Id != excludeCompanyId),
                ct);
        }

        public async Task<IReadOnlyList<Company>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Companies.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        }

        public async Task<Company?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.Companies.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<Company?> GetByRucAsync(string ruc, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(ruc))
                return null;

            ruc = ruc.Trim();

            return await _db.Companies.FirstOrDefaultAsync(x => x.Ruc == ruc, ct);
        }

        public void Update(Company company)
        {
            _db.Companies.Update(company);
        }
    }
}