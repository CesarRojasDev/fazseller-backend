using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Category : EntityBase
    {
        public const string DefaultName = "General";

        public long CompanyId { get; private set; }
        public string Name { get; private set; } = null!;
        public bool IsDefault { get; private set; }
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;

        private Category() { }

        public static Category Create(long companyId, string name)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var category = new Category { CompanyId = companyId };
            category.Rename(name);
            category.UpdatedAt = null;
            return category;
        }

        // Categoría inicial de una empresa nueva, que todavía no tiene Id
        public static Category CreateDefault(Company company) =>
            new() { Company = company, Name = DefaultName, IsDefault = true };

        public void Rename(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");
            if (name.Trim().Length > 100) throw new ArgumentException("El nombre es muy largo.");

            Name = name.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (IsDefault) throw new InvalidOperationException("No se puede desactivar la categoría principal.");

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
