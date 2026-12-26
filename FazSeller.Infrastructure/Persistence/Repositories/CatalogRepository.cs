using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class CatalogRepository : ICatalogRepository
    {
        private readonly AppDbContext _db;

        public CatalogRepository(AppDbContext db) => _db = db;

        public Task<List<Catalog>> GetAllAsync(long companyId, CancellationToken ct = default) =>
            _db.Catalogs
                .AsNoTracking()
                .AsSplitQuery()
                .Include(c => c.Categories)
                .Include(c => c.Products)
                .Where(c => c.CompanyId == companyId)
                .OrderBy(c => c.Name)
                .ToListAsync(ct);

        public Task<Catalog?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Catalogs
                .AsSplitQuery()
                .Include(c => c.Categories)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

        public Task<bool> ExistsNameAsync(long companyId, string name, long? excludeId, CancellationToken ct = default) =>
            _db.Catalogs.AnyAsync(c => c.CompanyId == companyId
                && c.Name.ToLower() == name.ToLower()
                && (excludeId == null || c.Id != excludeId), ct);

        public Task<int> CountCategoriesAsync(long companyId, IReadOnlyCollection<long> ids, CancellationToken ct = default) =>
            _db.Categories.CountAsync(c => c.CompanyId == companyId && ids.Contains(c.Id), ct);

        public Task<int> CountProductsAsync(long companyId, IReadOnlyCollection<long> ids, CancellationToken ct = default) =>
            _db.Products.CountAsync(p => p.CompanyId == companyId && ids.Contains(p.Id), ct);

        public Task<List<Product>> GetProductsAsync(Catalog catalog, int take, CancellationToken ct = default)
        {
            var products = _db.Products
                .AsNoTracking()
                .Where(p => p.CompanyId == catalog.CompanyId && p.IsActive);

            if (catalog.OnlyInStock)
                products = products.Where(p => p.Stock > 0);

            if (catalog.Selection == CatalogSelection.Products)
                return _db.CatalogProducts
                    .Where(cp => cp.CatalogId == catalog.Id)
                    .Join(products, cp => cp.ProductId, p => p.Id, (cp, p) => new { cp.Position, Product = p })
                    .OrderBy(x => x.Position)
                    .Select(x => x.Product)
                    .Take(take)
                    .ToListAsync(ct);

            if (catalog.Selection == CatalogSelection.Categories)
                products = products.Where(p =>
                    _db.CatalogCategories.Any(cc => cc.CatalogId == catalog.Id && cc.CategoryId == p.CategoryId));

            return products
                .Include(p => p.Category)
                .OrderBy(p => p.Category.Name)
                    .ThenBy(p => p.Name)
                    .ThenBy(p => p.Id)
                .Take(take)
                .ToListAsync(ct);
        }

        // El UPDATE no cambia el valor: solo toma el bloqueo de la fila en PostgreSQL
        public Task LockGenerationsAsync(long companyId, CancellationToken ct = default) =>
            _db.Companies
                .Where(c => c.Id == companyId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsActive, c => c.IsActive), ct);

        // Una generación que quedó a medias (por ejemplo, si se reinició el servidor) deja de contar
        public Task<int> CountGenerationsAsync(
            long companyId, DateTime since, DateTime staleBefore, CancellationToken ct = default) =>
            _db.CatalogGenerations.CountAsync(g => g.CompanyId == companyId
                && g.CreatedAt >= since
                && (g.Status == CatalogGenerationStatus.Completed
                    || (g.Status == CatalogGenerationStatus.InProgress && g.CreatedAt >= staleBefore)), ct);

        public Task<List<CatalogGeneration>> GetGenerationsAsync(
            long companyId, long catalogId, int take, CancellationToken ct = default) =>
            _db.CatalogGenerations
                .AsNoTracking()
                .Where(g => g.CompanyId == companyId && g.CatalogId == catalogId)
                .OrderByDescending(g => g.Id)
                .Take(take)
                .ToListAsync(ct);

        public void Add(Catalog catalog) => _db.Catalogs.Add(catalog);
        public void Remove(Catalog catalog) => _db.Catalogs.Remove(catalog);
        public void AddGeneration(CatalogGeneration generation) => _db.CatalogGenerations.Add(generation);
    }
}
