using FazSeller.Application.DTOs;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class ExecutionRepository : IExecutionRepository
    {
        private const int MaxHistoryItems = 100;
        private readonly AppDbContext _db;

        public ExecutionRepository(AppDbContext db) => _db = db;

        public Task<List<ListingPriceHistoryResponse>> GetPriceHistoryAsync(
            long productPlatformId, long companyId, CancellationToken ct = default) =>
            _db.ExecutionDetails
                .AsNoTracking()
                .Where(d => d.ProductPlatformId == productPlatformId
                         && d.Execution.CompanyId == companyId
                         && d.Execution.Type == ExecutionType.PriceChange)
                .OrderByDescending(d => d.Id)
                .Take(MaxHistoryItems)
                .Select(d => new ListingPriceHistoryResponse(
                    d.CreatedAt,
                    d.PreviousPrice,
                    d.NewPrice,
                    d.Execution.Message,
                    _db.Users
                        .Where(u => u.Id == d.Execution.CreatedByUserId)
                        .Select(u => u.FirstName + " " + u.LastName)
                        .FirstOrDefault()))
                .ToListAsync(ct);

        public void Add(Execution execution) => _db.Executions.Add(execution);
    }
}
