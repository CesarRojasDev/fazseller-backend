using System.Globalization;
using System.Text;
using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Brand : EntityBase
    {
        public const int MaxCodeLength = 5;
        private const int SuggestedCodeLength = 3;

        public long CompanyId { get; private set; }
        public string Name { get; private set; } = null!;
        public string Code { get; private set; } = null!;   // abreviatura que va en el SKU: SAM
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;

        private Brand() { }

        public static Brand Create(long companyId, string name, string code)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var brand = new Brand { CompanyId = companyId };
            brand.Update(name, code);
            brand.UpdatedAt = null;
            return brand;
        }

        // Cambiar la abreviatura no cambia los SKU ya generados
        public void Update(string name, string code)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");
            if (name.Trim().Length > 100) throw new ArgumentException("El nombre es muy largo.");

            Code = NormalizeCode(code);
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
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public static string NormalizeCode(string? code)
        {
            var value = code?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(value)) throw new ArgumentException("La abreviatura es obligatoria.");
            if (value.Length > MaxCodeLength)
                throw new ArgumentException($"La abreviatura no puede superar los {MaxCodeLength} caracteres.");
            if (!value.All(char.IsAsciiLetterOrDigit))
                throw new ArgumentException("La abreviatura solo puede tener letras sin tilde y números.");

            return value;
        }

        // "Samsung" -> SAM. Si ya está en uso: SAS, SAU... y luego SA2, SA3...
        public static string SuggestCode(string name, IReadOnlySet<string> usedCodes)
        {
            var letters = new string((name ?? string.Empty)
                .Normalize(NormalizationForm.FormD)
                .Where(char.IsAsciiLetterOrDigit)
                .Select(char.ToUpperInvariant)
                .ToArray());

            if (letters.Length == 0)
                throw new ArgumentException("Escribe una abreviatura para esta marca.");

            if (letters.Length <= SuggestedCodeLength && !usedCodes.Contains(letters))
                return letters;

            var start = letters[..Math.Min(SuggestedCodeLength - 1, letters.Length)];

            return letters.Skip(start.Length).Select(letter => $"{start}{letter}")
                .Concat(Enumerable.Range(2, 998).Select(n => start + n.ToString(CultureInfo.InvariantCulture)))
                .FirstOrDefault(code => !usedCodes.Contains(code))
                ?? throw new ArgumentException("Escribe una abreviatura para esta marca.");
        }
    }
}
