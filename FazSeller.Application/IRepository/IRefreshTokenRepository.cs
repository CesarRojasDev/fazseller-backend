using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IRefreshTokenRepository
    {
        // Bloquea al usuario dueño del token hasta que termine la transacción, para que la renovación
        // no se cruce con un cambio de contraseña o una desactivación. Null si el token no existe.
        Task<RefreshToken?> GetByHashForUpdateAsync(string tokenHash, CancellationToken ct = default);

        void Add(RefreshToken token);
        Task RevokeSessionAsync(Guid sessionId, CancellationToken ct = default);
        Task RevokeAllAsync(long userId, Guid? exceptSessionId = null, CancellationToken ct = default);
        Task DeleteExpiredAsync(long userId, CancellationToken ct = default);
    }
}
