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

            var supplier = new Supplier { CompanyId = companyId, CreatedAt = DateTime.UtcNow };
            supplier.Update(name, documentNumber);
            return supplier;
        }

        public void Update(string name, string? documentNumber)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");

            Name = name.Trim();
            DocumentNumber = string.IsNullOrWhiteSpace(documentNumber) ? null : documentNumber.Trim();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}