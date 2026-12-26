using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _db;

        public RefreshTokenRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<RefreshToken?> GetByHashForUpdateAsync(string tokenHash, CancellationToken ct = default)
        {
            // Actualización sin cambios: solo bloquea la fila del usuario
            var locked = await _db.Users
                .Where(u => _db.RefreshTokens.Any(t => t.TokenHash == tokenHash && t.UserId == u.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, u => u.IsActive), ct);

            if (locked == 0)
                return null;

            return await _db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
        }

        public void Add(RefreshToken token)
        {
            _db.RefreshTokens.Add(token);
        }

        public Task RevokeSessionAsync(Guid sessionId, CancellationToken ct = default) =>
            RevokeAsync(_db.RefreshTokens.Where(t => t.SessionId == sessionId), ct);

        public Task RevokeAllAsync(long userId, Guid? exceptSessionId = null, CancellationToken ct = default) =>
            RevokeAsync(_db.RefreshTokens.Where(t =>
                t.UserId == userId && (exceptSessionId == null || t.SessionId != exceptSessionId)), ct);

        public Task DeleteExpiredAsync(long userId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            return _db.RefreshTokens
                .Where(t => t.UserId == userId && t.ExpiresAt <= now)
                .ExecuteDeleteAsync(ct);
        }

        private static Task RevokeAsync(IQueryable<RefreshToken> tokens, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            return tokens
                .Where(t => t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.RevokedAt, now)
                    .SetProperty(t => t.UpdatedAt, now), ct);
        }
    }
}
