using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class PlatformRepository : IPlatformRepository
    {
        private readonly AppDbContext _db;

        public PlatformRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Platform platform)
        {
            _db.Platforms.Add(platform);
        }

        public async Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        {
            return await _db.Platforms.AnyAsync(x => x.Code == code, ct);
        }

        public async Task<IReadOnlyList<Platform>> GetAllActiveAsync(CancellationToken ct = default)
        {
            return await _db.Platforms
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Platform>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Platforms
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Platform?> GetByCodeAsync(string code, CancellationToken ct = default)
        {
            return await _db.Platforms.FirstOrDefaultAsync(x => x.Code == code, ct);
        }

        public async Task<Platform?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.Platforms.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public void Update(Platform platform)
        {
            _db.Platforms.Update(platform);
        }
    }
}