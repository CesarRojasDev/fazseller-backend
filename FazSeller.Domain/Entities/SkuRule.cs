using System.Globalization;
using System.Text;
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Cómo se arma el SKU. Sin CategoryId es la regla por defecto de la empresa,
    // que usan todas las categorías que no tienen una propia.
    public class SkuRule : EntityBase
    {
        public const string DefaultPrefix = "PROD";
        public const int MaxNextNumber = 999_999_999;
        private const int MaxPrefixLength = 10;
        private const int MaxDigits = 9;
        private const int NameCodeLength = 3;
        private static readonly string[] AllowedSeparators = ["", "-", "_", ".", "/"];

        public long CompanyId { get; private set; }
        public long? CategoryId { get; private set; }
        public SkuFormat Format { get; private set; } = SkuFormat.PrefixNumber;
        public string? Prefix { get; private set; }   // null solo en NumberOnly
        public string Separator { get; private set; } = "-";
        public int Digits { get; private set; } = 4;
        public int NextNumber { get; private set; } = 1;
        public Company Company { get; private set; } = null!;
        public Category? Category { get; private set; }

        private SkuRule() { }

        // Regla inicial de una empresa nueva, que todavía no tiene Id
        public static SkuRule CreateDefault(Company company) =>
            new() { Company = company, Prefix = DefaultPrefix };

        public static SkuRule CreateForCategory(long companyId, long categoryId,
            SkuFormat format, string? prefix, string separator, int digits, int nextNumber)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");
            if (categoryId <= 0) throw new ArgumentException("La categoría es inválida.");

            var rule = new SkuRule { CompanyId = companyId, CategoryId = categoryId };
            rule.Configure(format, prefix, separator, digits, nextNumber);
            rule.UpdatedAt = null;
            return rule;
        }

        public void Configure(SkuFormat format, string? prefix, string separator, int digits, int nextNumber)
        {
            if (!Enum.IsDefined(format)) throw new ArgumentException("El formato del SKU es inválido.");
            if (!AllowedSeparators.Contains(separator))
                throw new ArgumentException("El separador debe ser '-', '_', '.', '/' o quedar vacío.");
            if (digits is < 1 or > MaxDigits)
                throw new ArgumentException($"La cantidad de dígitos debe estar entre 1 y {MaxDigits}.");
            if (nextNumber is < 1 or > MaxNextNumber)
                throw new ArgumentException($"El próximo número debe estar entre 1 y {MaxNextNumber}.");

            Prefix = format == SkuFormat.NumberOnly ? null : NormalizePrefix(prefix);
            Format = format;
            Separator = separator;
            Digits = digits;
            NextNumber = nextNumber;
            UpdatedAt = DateTime.UtcNow;
        }

        public static string NormalizePrefix(string? prefix)
        {
            var value = prefix?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(value)) throw new ArgumentException("El prefijo es obligatorio.");
            if (value.Length > MaxPrefixLength)
                throw new ArgumentException($"El prefijo no puede superar los {MaxPrefixLength} caracteres.");
            if (!value.All(char.IsAsciiLetterOrDigit))
                throw new ArgumentException("El prefijo solo puede tener letras sin tilde y números.");

            return value;
        }

        public string BuildSku(int number, string? productName, int year)
        {
            var middle = Format switch
            {
                SkuFormat.PrefixYearNumber => (year % 100).ToString("D2", CultureInfo.InvariantCulture),
                SkuFormat.PrefixNameNumber => NameCode(productName),
                _ => string.Empty
            };

            var parts = new[] { Prefix, middle, number.ToString($"D{Digits}", CultureInfo.InvariantCulture) };
            return string.Join(Separator, parts.Where(p => !string.IsNullOrEmpty(p)));
        }

        // "Ñandú 20" -> "NAN". Sin nombre, el SKU queda sin esta parte.
        private static string NameCode(string? productName) =>
            new((productName ?? string.Empty)
                .Normalize(NormalizationForm.FormD)
                .Where(char.IsAsciiLetterOrDigit)
                .Take(NameCodeLength)
                .Select(char.ToUpperInvariant)
                .ToArray());
    }
}
