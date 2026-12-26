using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _db;

        public CategoryRepository(AppDbContext db) => _db = db;

        public Task<List<Category>> GetAllAsync(long companyId, bool includeInactive, CancellationToken ct = default) =>
            _db.Categories
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && (includeInactive || c.IsActive))
                .OrderByDescending(c => c.IsDefault)
                    .ThenBy(c => c.Name)
                .ToListAsync(ct);

        public Task<Category?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

        public async Task<Category?> GetByIdForUpdateAsync(long id, long companyId, CancellationToken ct = default)
        {
            // Actualización sin cambios: solo bloquea la fila de la categoría
            await _db.Categories
                .Where(c => c.Id == id && c.CompanyId == companyId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsActive, c => c.IsActive), ct);

            return await GetByIdAsync(id, companyId, ct);
        }

        public Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default) =>
            _db.Categories.AnyAsync(c => c.CompanyId == companyId
                && c.Name.ToLower() == name.ToLower()
                && (excludeId == null || c.Id != excludeId), ct);

        public void Add(Category category) => _db.Categories.Add(category);
    }
}
