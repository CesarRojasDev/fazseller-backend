using FazSeller.Application.DTOs;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class ProductPlatformRepository : IProductPlatformRepository
    {
        private readonly AppDbContext _db;

        public ProductPlatformRepository(AppDbContext db)
        {
            _db = db;
        }

        // ProductPlatform no tiene CompanyId: el filtro multi-tenant pasa por Product.CompanyId.

        public Task<ProductPlatform?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.ProductPlatforms
                .Include(pp => pp.Product)
                    .ThenInclude(p => p.Stocks)
                .Include(pp => pp.PlatformAccount)
                .FirstOrDefaultAsync(pp => pp.Id == id && pp.Product.CompanyId == companyId, ct);

        public async Task<PagedResponse<ProductPlatform>> GetAllAsync(long companyId, ProductPlatformFilterRequest filter, CancellationToken ct = default)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 200 ? 50 : filter.PageSize;

            var query = _db.ProductPlatforms
                .AsNoTracking()
                .Where(pp => pp.Product.CompanyId == companyId);

            if (filter.ProductId.HasValue)
                query = query.Where(pp => pp.ProductId == filter.ProductId.Value);

            if (filter.PlatformAccountId.HasValue)
                query = query.Where(pp => pp.PlatformAccountId == filter.PlatformAccountId.Value);

            if (filter.Status.HasValue)
                query = query.Where(pp => pp.Status == filter.Status.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(pp => pp.IsActive == filter.IsActive.Value);

            var totalItems = await query.CountAsync(ct);

            var items = await query
                .Include(pp => pp.Product)
                .Include(pp => pp.PlatformAccount)
                .OrderBy(pp => pp.Product.Sku)
                .ThenBy(pp => pp.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResponse<ProductPlatform>(items, page, pageSize, totalItems, totalPages);
        }

        public async Task<IReadOnlyList<ProductPlatform>> GetByProductIdAsync(long productId, long companyId, CancellationToken ct = default) =>
            await _db.ProductPlatforms
                .AsNoTracking()
                .Include(pp => pp.Product)
                .Include(pp => pp.PlatformAccount)
                .Where(pp => pp.ProductId == productId && pp.Product.CompanyId == companyId)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<ProductPlatform>> GetByPlatformAccountIdAsync(long platformAccountId, long companyId, CancellationToken ct = default) =>
            await _db.ProductPlatforms
                .AsNoTracking()
                .Include(pp => pp.Product)
                .Include(pp => pp.PlatformAccount)
                .Where(pp => pp.PlatformAccountId == platformAccountId && pp.Product.CompanyId == companyId)
                .ToListAsync(ct);

        // Con tracking: el sincronizador normalmente modifica estos registros después de enviarlos.
        public async Task<IReadOnlyList<ProductPlatform>> GetPendingSyncAsync(long platformAccountId, long companyId, CancellationToken ct = default) =>
            await _db.ProductPlatforms
                .Include(pp => pp.Product)
                .Include(pp => pp.PlatformAccount)
                .Where(pp => pp.PlatformAccountId == platformAccountId
                          && pp.Product.CompanyId == companyId
                          && pp.IsActive
                          && (pp.CurrentPrice != pp.SentPrice
                              || pp.CurrentStock != pp.SentStock
                              || pp.Status == ProductPlatformStatus.Error))
                .ToListAsync(ct);

        // Con tracking, producto, stock y cuenta: para recalcular precio y stock
        public async Task<IReadOnlyList<ProductPlatform>> GetActiveForRefreshAsync(
            long companyId, IReadOnlyCollection<long>? productIds = null, long? platformAccountId = null,
            bool onlyDefaultWarehouse = false, CancellationToken ct = default)
        {
            var query = _db.ProductPlatforms
                .Include(pp => pp.Product)
                    .ThenInclude(p => p.Stocks)
                .Include(pp => pp.PlatformAccount)
                .Where(pp => pp.Product.CompanyId == companyId && pp.IsActive);

            if (productIds is not null)
                query = query.Where(pp => productIds.Contains(pp.ProductId));

            if (platformAccountId is not null)
                query = query.Where(pp => pp.PlatformAccountId == platformAccountId);

            if (onlyDefaultWarehouse)
                query = query.Where(pp => pp.PlatformAccount.WarehouseId == null);

            return await query.ToListAsync(ct);
        }

        public async Task<IReadOnlyList<ProductPlatform>> GetByAccountAndProductIdsAsync(long platformAccountId, long companyId, IEnumerable<long> productIds, CancellationToken ct = default)
        {
            var ids = productIds.ToList();

            return await _db.ProductPlatforms
                .Where(pp => pp.PlatformAccountId == platformAccountId
                          && pp.Product.CompanyId == companyId
                          && ids.Contains(pp.ProductId))
                .ToListAsync(ct);
        }

        public Task<bool> ExistsAsync(long productId, long platformAccountId, CancellationToken ct = default) =>
            _db.ProductPlatforms.AnyAsync(pp => pp.ProductId == productId && pp.PlatformAccountId == platformAccountId, ct);

        public void Add(ProductPlatform productPlatform) => _db.ProductPlatforms.Add(productPlatform);
    }
}