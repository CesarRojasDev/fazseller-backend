using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Warehouse : AuditableEntity
    {
        public long CompanyId { get; private set; }
        public string Name { get; private set; } = null!;
        public string? Address { get; private set; }
        public bool IsDefault { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Warehouse() { }

        public static Warehouse Create(long companyId, string name, string? address = null, bool isDefault = false)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var warehouse = new Warehouse
            {
                CompanyId = companyId,
                IsDefault = isDefault,
                CreatedAt = DateTime.UtcNow
            };

            warehouse.Update(name, address);
            return warehouse;
        }

        public void Update(string name, string? address)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");
            if (name.Trim().Length > 100) throw new ArgumentException("El nombre es muy largo.");
            if (address?.Trim().Length > 250) throw new ArgumentException("La dirección es muy larga.");

            Name = name.Trim();
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetAsDefault()
        {
            if (!IsActive) throw new InvalidOperationException("Un almacén inactivo no puede ser el principal.");

            IsDefault = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveDefault()
        {
            IsDefault = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (IsDefault) throw new InvalidOperationException("No se puede desactivar el almacén principal.");

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}