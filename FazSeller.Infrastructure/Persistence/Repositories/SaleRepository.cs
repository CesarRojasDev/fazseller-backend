using FazSeller.Application.DTOs;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly AppDbContext _db;

        public SaleRepository(AppDbContext db) => _db = db;

        public Task<Dictionary<long, string>> GetUserNamesAsync(
            IReadOnlyCollection<long> ids, CancellationToken ct = default) =>
            _db.Set<User>()
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FirstName + " " + u.LastName, ct);

        public Task<Sale?> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            _db.Set<Sale>()
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .Include(s => s.Payments)
                .Include(s => s.PlatformAccount)
                .Include(s => s.Documents)
                .AsSplitQuery()
                .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);

        public async Task<PagedResponse<Sale>> GetAllAsync(
            long companyId, SaleFilterRequest filter, CancellationToken ct = default)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 200 ? 50 : filter.PageSize;

            var query = _db.Set<Sale>()
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId);

            if (filter.Status.HasValue)
                query = query.Where(s => s.Status == filter.Status.Value);

            if (filter.CustomerId.HasValue)
                query = query.Where(s => s.CustomerId == filter.CustomerId.Value);

            if (filter.PlatformAccountId.HasValue)
                query = query.Where(s => s.PlatformAccountId == filter.PlatformAccountId.Value);

            if (filter.DocumentType.HasValue)
                query = query.Where(s => s.Documents.Any(d => d.Type == filter.DocumentType.Value));

            if (filter.From.HasValue)
            {
                var from = filter.From.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(s => s.SoldAt >= from);
            }

            if (filter.To.HasValue)
            {
                var toExclusive = filter.To.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                query = query.Where(s => s.SoldAt < toExclusive);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim().ToUpperInvariant();
                query = query.Where(s => s.Documents.Any(d => d.DocumentNumber.Contains(term))
                    || (s.PlatformOrderNumber != null && s.PlatformOrderNumber.Contains(term)));
            }

            var totalItems = await query.CountAsync(ct);

            var items = await query
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .Include(s => s.Payments)
                .Include(s => s.PlatformAccount)
                .Include(s => s.Documents)
                .AsSplitQuery()
                .OrderByDescending(s => s.SoldAt)
                    .ThenByDescending(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResponse<Sale>(items, page, pageSize, totalItems, totalPages);
        }

        public Task<List<Product>> GetProductsForUpdateAsync(
            long companyId, IReadOnlyCollection<long> productIds, CancellationToken ct = default) =>
            _db.Products
                .Include(p => p.Stocks) // stock por almacén
                .Where(p => p.CompanyId == companyId && productIds.Contains(p.Id))
                .ToListAsync(ct);

        public async Task<int> GetLastCorrelativeAsync(
            long companyId, string series, CancellationToken ct = default) =>
            await _db.Set<SaleDocument>()
                .Where(d => d.CompanyId == companyId && d.Series == series)
                .MaxAsync(d => (int?)d.Correlative, ct) ?? 0;

        public Task<bool> SaleExistsAsync(long companyId, long saleId, CancellationToken ct = default) =>
            _db.Set<Sale>().AnyAsync(s => s.Id == saleId && s.CompanyId == companyId, ct);

        public Task<bool> PlatformOrderExistsAsync(
            long companyId, long platformAccountId, string orderNumber, CancellationToken ct = default) =>
            _db.Set<Sale>().AnyAsync(s => s.CompanyId == companyId
                && s.PlatformAccountId == platformAccountId
                && s.PlatformOrderNumber == orderNumber
                && s.Status != SaleStatus.Cancelled, ct);

        public void Add(Sale sale) => _db.Set<Sale>().Add(sale);

        public void AddStockMovement(StockMovement movement) => _db.Set<StockMovement>().Add(movement);
    }
}