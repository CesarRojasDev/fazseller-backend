using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Supplier : EntityBase
    {
        public long CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? DocumentNumber { get; private set; }

        private Supplier() { }

        public static Supplier Create(long companyId, string name, string? documentNumber = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");

            return new Supplier
            {
                CompanyId = companyId,
                Name = name.Trim(),
                DocumentNumber = documentNumber?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}