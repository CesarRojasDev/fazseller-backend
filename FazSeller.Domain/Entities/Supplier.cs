using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Supplier : EntityBase
    {
        public long CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty; // razón social
        public IdentityDocumentType? DocumentType { get; private set; }
        public string? DocumentNumber { get; private set; }
        public string? Address { get; private set; }
        public string? Phone { get; private set; }
        public string? Email { get; private set; }
        public string? ContactName { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Supplier() { }

        public static Supplier Create(
            long companyId, string name,
            IdentityDocumentType? documentType = null, string? documentNumber = null,
            string? address = null, string? phone = null,
            string? email = null, string? contactName = null)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var supplier = new Supplier { CompanyId = companyId };
            supplier.Update(name, documentType, documentNumber, address, phone, email, contactName);
            supplier.UpdatedAt = null; // recién creado
            return supplier;
        }

        public void Update(
            string name, IdentityDocumentType? documentType, string? documentNumber,
            string? address, string? phone, string? email, string? contactName)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");

            var number = IdentityDocument.Normalize(documentType, documentNumber);

            Name = name.Trim();
            DocumentType = documentType;
            DocumentNumber = number;
            Address = Clean(address);
            Phone = Clean(phone);
            Email = Clean(email)?.ToLowerInvariant();
            ContactName = Clean(contactName);
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
            UpdatedAt = DateTime.UtcNow;
        }

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}