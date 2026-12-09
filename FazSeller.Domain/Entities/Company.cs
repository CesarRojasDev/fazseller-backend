using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Company : EntityBase
    {
        public string Name { get; private set; } = string.Empty;
        public string Ruc { get; private set; } = string.Empty;
        public string? Email { get; private set; }
        public string? Phone { get; private set; }
        public string? LegalName { get; private set; }
        public bool IsActive { get; private set; } = true;

        public string? Address { get; private set; }
        public string? City { get; private set; }
        public string? Country { get; private set; }

        public string? LogoUrl { get; private set; }
        public string? Website { get; private set; }
        public string TimeZone { get; private set; } = "America/Lima";
        public Currency Currency { get; private set; } = Currency.PEN;

        public ICollection<User> Users { get; private set; } = new List<User>();
        public Subscription? Subscription { get; private set; }

        private Company() { }

        private Company(string name, string ruc, string? phone = null, string? email = null)
        {
            Name = name;
            Ruc = ruc;
            Phone = phone;
            Email = email;
        }

        public static Company Create(string name, string ruc, string? phone = null, string? email = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(ruc))
                throw new ArgumentException("El RUC es obligatorio.");

            return new Company(name, ruc, phone, email);
        }

        public void Update(string name, string? phone = null, string? email = null, string? address = null, string? city = null, string? country = null,
           string? logoUrl = null, string? website = null, string? timeZone = null, Currency? currency = null, string? legalName = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            Name = name;
            Phone = phone;
            Email = email;
            Address = address;
            City = city;
            Country = country;
            LogoUrl = logoUrl;
            Website = website;

            LegalName = legalName?.Trim();

            TimeZone = timeZone ?? TimeZone;
            Currency = currency ?? Currency;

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