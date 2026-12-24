using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Common
{
    public static class IdentityDocument
    {
        public static string? Normalize(IdentityDocumentType? type, string? number)
        {
            number = string.IsNullOrWhiteSpace(number) ? null : number.Trim().ToUpperInvariant();

            if ((type is null) != (number is null))
                throw new ArgumentException("Indica el tipo y el número de documento.");
            if (type is { } t && !Enum.IsDefined(t))
                throw new ArgumentException("El tipo de documento es inválido.");
            if (type == IdentityDocumentType.Dni && !IsDigits(number!, 8))
                throw new ArgumentException("El DNI debe tener 8 dígitos.");
            if (type == IdentityDocumentType.Ruc && !IsDigits(number!, 11))
                throw new ArgumentException("El RUC debe tener 11 dígitos.");

            return number;
        }

        private static bool IsDigits(string value, int length) =>
            value.Length == length && value.All(char.IsAsciiDigit);
    }
}