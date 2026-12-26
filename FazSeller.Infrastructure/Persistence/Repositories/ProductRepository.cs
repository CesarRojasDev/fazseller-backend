using FazSeller.Application.DTOs;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Product?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
           _db.Products
               .Include(p => p.Category)
               .Include(p => p.Brand)
               .Include(p => p.Stocks)
                   .ThenInclude(s => s.Warehouse)
               .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId, ct);

        public async Task<PagedResponse<Product>> GetAllAsync(long companyId, ProductFilterRequest filter, CancellationToken ct = default)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 200 ? 50 : filter.PageSize;

            var query = _db.Products
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter.Sku))
                query = query.Where(p => p.Sku.Contains(filter.Sku));

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(p => p.Name != null && p.Name.Contains(filter.Name));

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

            if (filter.BrandId.HasValue)
                query = query.Where(p => p.BrandId == filter.BrandId.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(p => p.IsActive == filter.IsActive.Value);

            var totalItems = await query.CountAsync(ct);

            var items = await query
             .Include(p => p.Category)
             .Include(p => p.Brand)
             .Include(p => p.Stocks)
                 .ThenInclude(s => s.Warehouse)
             .OrderBy(p => p.Name)
             .Skip((page - 1) * pageSize)
             .Take(pageSize)
             .ToListAsync(ct);

            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResponse<Product>(items, page, pageSize, totalItems, totalPages);
        }

        public async Task<IReadOnlyList<Product>> GetByCompanyIdAndSkusAsync(long companyId, IEnumerable<string> skus, CancellationToken ct = default) =>
            await _db.Products
                 .Include(p => p.Stocks)
                 .Where(p => p.CompanyId == companyId && skus.Contains(p.Sku))
                 .ToListAsync(ct);

        public async Task<IReadOnlyList<Product>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default) =>
            await _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Stocks)
                    .ThenInclude(s => s.Warehouse)
                .Where(p => p.CompanyId == companyId)
                .ToListAsync(ct);

        public Task<bool> ExistsBySkuAsync(long companyId, string sku, CancellationToken ct = default) =>
            _db.Products.AnyAsync(p => p.CompanyId == companyId && p.Sku == sku, ct);

        public Task<List<string>> GetSkusStartingWithAsync(long companyId, string start, CancellationToken ct = default) =>
            _db.Products
                .Where(p => p.CompanyId == companyId && p.Sku.ToUpper().StartsWith(start.ToUpper()))
                .Select(p => p.Sku)
                .ToListAsync(ct);

        public Task<int> CountByCompanyIdAsync(long companyId, CancellationToken ct = default) =>
            _db.Products.CountAsync(p => p.CompanyId == companyId, ct);

        public void Add(Product product) => _db.Products.Add(product);
        public void Update(Product product) => _db.Products.Update(product);

        public void AddStockMovement(StockMovement movement) => _db.Set<StockMovement>().Add(movement);
    }
}