
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class PlatformAccount : EntityBase
    {
        public long CompanyId { get; private set; }
        public long PlatformId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Credentials { get; private set; } // JSONB
        public bool IsActive { get; private set; } = true;
        public string? SellerRuc { get; private set; }         // solo informativo: los comprobantes usan el RUC de la empresa
        public string? SellerLegalName { get; private set; }
        public long? WarehouseId { get; private set; }         // de dónde despacha; null = almacén principal
        public decimal FixedCost { get; private set; }         // costo fijo por venta: envío, empaque
        public PriceRounding PriceRounding { get; private set; } = PriceRounding.None;
        public Company Company { get; private set; } = null!;
        public Platform Platform { get; private set; } = null!;
        public Warehouse? Warehouse { get; private set; }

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

        public void SetSeller(string? ruc, string? legalName)
        {
            ruc = string.IsNullOrWhiteSpace(ruc) ? null : ruc.Trim();
            legalName = string.IsNullOrWhiteSpace(legalName) ? null : legalName.Trim();

            if (ruc is not null && !Company.IsValidRuc(ruc)) throw new ArgumentException("El RUC no es válido.");
            if (legalName?.Length > 200) throw new ArgumentException("La razón social es muy larga.");

            SellerRuc = ruc;
            SellerLegalName = legalName;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ConfigureSales(long? warehouseId, decimal fixedCost, PriceRounding priceRounding)
        {
            if (warehouseId is <= 0) throw new ArgumentException("El almacén es inválido.");
            if (fixedCost < 0) throw new ArgumentException("El costo fijo no puede ser negativo.");
            if (!Enum.IsDefined(priceRounding)) throw new ArgumentException("El redondeo es inválido.");

            WarehouseId = warehouseId;
            FixedCost = Math.Round(fixedCost, 2, MidpointRounding.AwayFromZero);
            PriceRounding = priceRounding;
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