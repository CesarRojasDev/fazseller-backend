using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    // Cada fila es un token de un solo uso. Los tokens de un mismo inicio de sesión comparten SessionId.
    public class RefreshToken : EntityBase
    {
        // Margen para dos pestañas (o un reintento de red) que renuevan con el mismo token a la vez
        private static readonly TimeSpan ReuseGracePeriod = TimeSpan.FromSeconds(30);

        public long UserId { get; private set; }
        public Guid SessionId { get; private set; }
        public string TokenHash { get; private set; } = string.Empty;
        public DateTime ExpiresAt { get; private set; }
        public DateTime? UsedAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public User User { get; private set; } = null!;

        private RefreshToken() { }

        public static RefreshToken Create(User user, Guid sessionId, string tokenHash, DateTime expiresAt)
        {
            if (user is null)
                throw new ArgumentException("El usuario es obligatorio.");

            if (sessionId == Guid.Empty)
                throw new ArgumentException("La sesión es obligatoria.");

            if (string.IsNullOrWhiteSpace(tokenHash))
                throw new ArgumentException("El token es obligatorio.");

            return new RefreshToken
            {
                User = user,
                SessionId = sessionId,
                TokenHash = tokenHash,
                ExpiresAt = expiresAt
            };
        }

        public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;

        // Un token ya usado que reaparece fuera del margen puede ser una copia robada
        public bool IsReused(DateTime now) => UsedAt is { } usedAt && now - usedAt > ReuseGracePeriod;

        public void MarkAsUsed(DateTime now)
        {
            UsedAt ??= now;
            UpdatedAt = now;
        }
    }
}
