using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Company : EntityBase
    {
        public string Name { get; private set; } = string.Empty;
        public string? Email { get; private set; }
        public string? Phone { get; private set; }
        public bool IsActive { get; private set; } = true;

        public string? Address { get; private set; }
        public string? City { get; private set; }
        public string? Country { get; private set; }
        public string? LogoUrl { get; private set; }
        public string? Website { get; private set; }
        public string TimeZone { get; private set; } = "America/Lima";
        public Currency Currency { get; private set; } = Currency.PEN;

        // Fiscal data (optional until the company enables invoicing)
        public string? Ruc { get; private set; }
        public string? LegalName { get; private set; }
        public string? FiscalAddress { get; private set; }
        public string? Ubigeo { get; private set; }
        public TaxRegime TaxRegime { get; private set; } = TaxRegime.None;
        public FiscalStatus FiscalStatus { get; private set; } = FiscalStatus.None;

        public bool CanInvoice =>
            FiscalStatus == FiscalStatus.Verified &&
            !string.IsNullOrWhiteSpace(Ruc) &&
            !string.IsNullOrWhiteSpace(LegalName) &&
            !string.IsNullOrWhiteSpace(FiscalAddress);

        public ICollection<User> Users { get; private set; } = new List<User>();
        public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

        private Company() { }

        private Company(string name, string? phone, string? email)
        {
            Name = name;
            Phone = phone;
            Email = email;
        }

        public static Company Create(string name, string? phone = null, string? email = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            return new Company(name.Trim(), phone?.Trim(), email?.Trim());
        }

        public void Update(string name, string? phone = null, string? email = null, string? address = null,
            string? city = null, string? country = null, string? logoUrl = null, string? website = null,
            string? timeZone = null, Currency? currency = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            Name = name.Trim();
            Phone = phone;
            Email = email;
            Address = address;
            City = city;
            Country = country;
            LogoUrl = logoUrl;
            Website = website;

            TimeZone = timeZone ?? TimeZone;
            Currency = currency ?? Currency;

            UpdatedAt = DateTime.UtcNow;
        }

        public void EnableInvoicing(string ruc, string legalName, string fiscalAddress, string ubigeo, TaxRegime taxRegime)
        {
            if (!IsValidRuc(ruc))
                throw new ArgumentException("El RUC no es válido.");

            if (string.IsNullOrWhiteSpace(legalName))
                throw new ArgumentException("La razón social es obligatoria.");

            if (string.IsNullOrWhiteSpace(fiscalAddress))
                throw new ArgumentException("La dirección fiscal es obligatoria.");

            if (string.IsNullOrWhiteSpace(ubigeo) || ubigeo.Trim().Length != 6 || !ubigeo.Trim().All(char.IsDigit))
                throw new ArgumentException("El ubigeo debe tener 6 dígitos.");

            if (taxRegime == TaxRegime.None)
                throw new ArgumentException("El régimen tributario es obligatorio.");

            Ruc = ruc.Trim();
            LegalName = legalName.Trim();
            FiscalAddress = fiscalAddress.Trim();
            Ubigeo = ubigeo.Trim();
            TaxRegime = taxRegime;

            // Any change in fiscal data requires verification again
            FiscalStatus = FiscalStatus.Pending;
            UpdatedAt = DateTime.UtcNow;
        }

        public void VerifyFiscalData()
        {
            if (FiscalStatus != FiscalStatus.Pending)
                throw new InvalidOperationException("No hay datos fiscales pendientes de verificación.");

            FiscalStatus = FiscalStatus.Verified;
            UpdatedAt = DateTime.UtcNow;
        }

        public void DisableInvoicing()
        {
            Ruc = null;
            LegalName = null;
            FiscalAddress = null;
            Ubigeo = null;
            TaxRegime = TaxRegime.None;
            FiscalStatus = FiscalStatus.None;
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

        public void StartSubscription(Plan plan)
        {
            if (Subscriptions.Any(s => s.Status == SubscriptionStatus.Active))
                throw new InvalidOperationException("La empresa ya tiene una suscripción activa.");

            Subscriptions.Add(Subscription.Create(this, plan));
            UpdatedAt = DateTime.UtcNow;
        }

        internal static bool IsValidRuc(string? ruc)
        {
            if (string.IsNullOrWhiteSpace(ruc)) return false;

            ruc = ruc.Trim();
            if (ruc.Length != 11 || !ruc.All(char.IsDigit)) return false;

            var prefix = ruc[..2];
            if (prefix is not ("10" or "15" or "17" or "20")) return false;

            int[] weights = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            var sum = 0;
            for (var i = 0; i < 10; i++)
                sum += (ruc[i] - '0') * weights[i];

            var check = (11 - sum % 11) % 10;
            return check == ruc[10] - '0';
        }
    }
}