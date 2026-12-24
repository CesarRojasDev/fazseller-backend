using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using FazSeller.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _db;

    public SupplierRepository(AppDbContext context) => _db = context;

    public Task<bool> ExistsDocumentAsync(
    long companyId, IdentityDocumentType documentType, string documentNumber,
    long? excludeId, CancellationToken ct) =>
    _db.Set<Supplier>().AnyAsync(
        s => s.CompanyId == companyId
            && s.DocumentType == documentType
            && s.DocumentNumber == documentNumber
            && s.Id != excludeId, ct);

    public Task<List<Supplier>> GetAllAsync(long companyId, CancellationToken ct) =>
        _db.Set<Supplier>().AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

    public Task<Supplier?> GetByIdAsync(long id, long companyId, CancellationToken ct) =>
        _db.Set<Supplier>().FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);

    public Task<bool> ExistsDocumentAsync(long companyId, string documentNumber, long? excludeId, CancellationToken ct) =>
        _db.Set<Supplier>().AnyAsync(
            s => s.CompanyId == companyId && s.DocumentNumber == documentNumber && s.Id != excludeId, ct);

    public Task<bool> HasPurchasesAsync(long id, CancellationToken ct) =>
        _db.Set<Purchase>().AnyAsync(p => p.SupplierId == id, ct);

    public void Add(Supplier supplier) => _db.Set<Supplier>().Add(supplier);

    public void Remove(Supplier supplier) => _db.Set<Supplier>().Remove(supplier);
}