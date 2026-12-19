using FazSeller.Application.DTOs;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly AppDbContext _db;

        public PurchaseRepository(AppDbContext db) => _db = db;


        public Task<bool> ExistsDocumentAsync(long companyId, long supplierId, PurchaseDocumentType type, string number, CancellationToken ct = default) =>
            _db.Set<Purchase>().AnyAsync(p => p.CompanyId == companyId && p.SupplierId == supplierId
                && p.DocumentType == type && p.DocumentNumber == number, ct);

        public Task<Purchase?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Set<Purchase>()
                .Include(p => p.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId, ct);

        public async Task<PagedResponse<Purchase>> GetAllAsync(long companyId, PurchaseFilterRequest filter, CancellationToken ct = default)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 200 ? 50 : filter.PageSize;

            var query = _db.Set<Purchase>()
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId);

            if (filter.SupplierId.HasValue)
                query = query.Where(p => p.SupplierId == filter.SupplierId.Value);

            if (filter.Status.HasValue)
                query = query.Where(p => p.Status == filter.Status.Value);

            var totalItems = await query.CountAsync(ct);

            var items = await query
                .Include(p => p.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(p => p.CreatedAt)
                    .ThenByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResponse<Purchase>(items, page, pageSize, totalItems, totalPages);
        }

        public Task<bool> SupplierExistsAsync(long companyId, long supplierId, CancellationToken ct = default) =>
            _db.Set<Supplier>().AnyAsync(s => s.Id == supplierId && s.CompanyId == companyId, ct);

        public Task<int> CountProductsAsync(long companyId, IReadOnlyCollection<long> productIds, CancellationToken ct = default) =>
            _db.Products.CountAsync(p => p.CompanyId == companyId && productIds.Contains(p.Id), ct);

        public void Add(Purchase purchase) => _db.Set<Purchase>().Add(purchase);

        public void AddStockMovement(StockMovement movement) => _db.Set<StockMovement>().Add(movement);
    }
}