
using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class PlatformAccount : EntityBase
    {
        public long CompanyId { get; private set; }
        public long PlatformId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Credentials { get; private set; } // JSONB
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;
        public Platform Platform { get; private set; } = null!;

        private PlatformAccount() { }

        private PlatformAccount(long companyId, long platformId, string name, string? encryptedCredentials)
        {
            CompanyId = companyId;
            PlatformId = platformId;
            Name = name;
            Credentials = encryptedCredentials;
            CreatedAt = DateTime.UtcNow;
        }

        public static PlatformAccount Create(long companyId, long platformId, string name, string? encryptedCredentials = null)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (platformId <= 0)
                throw new ArgumentException("El PlatformId es inválido.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            return new PlatformAccount(companyId, platformId, name, encryptedCredentials);
        }

        public void UpdateCredentials(string encryptedCredentials)
        {
            Credentials = encryptedCredentials;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Rename(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}