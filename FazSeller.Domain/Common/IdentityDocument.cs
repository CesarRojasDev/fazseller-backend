using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Common
{
    public static class IdentityDocument
    {
        // Sin tipo: 8 dígitos es DNI y 11 es RUC. Un tipo indicado siempre se respeta.
        public static (IdentityDocumentType? Type, string? Number) Normalize(IdentityDocumentType? type, string? number)
        {
            number = string.IsNullOrWhiteSpace(number) ? null : number.Trim().ToUpperInvariant();

            if (type is null && number is null)
                return (null, null);
            if (number is null)
                throw new ArgumentException("Ingresa el número de documento.");

            type ??= InferType(number)
                ?? throw new ArgumentException("Selecciona el tipo de documento: solo se deduce con 8 dígitos (DNI) u 11 dígitos (RUC).");

            if (type is { } t && !Enum.IsDefined(t))
                throw new ArgumentException("El tipo de documento es inválido.");
            if (type == IdentityDocumentType.Dni && !IsDigits(number, 8))
                throw new ArgumentException("El DNI debe tener 8 dígitos.");
            if (type == IdentityDocumentType.Ruc && !IsDigits(number, 11))
                throw new ArgumentException("El RUC debe tener 11 dígitos.");

            return (type, number);
        }

        private static IdentityDocumentType? InferType(string number)
        {
            if (IsDigits(number, 8)) return IdentityDocumentType.Dni;
            if (IsDigits(number, 11)) return IdentityDocumentType.Ruc;
            return null;
        }

        private static bool IsDigits(string value, int length) =>
            value.Length == length && value.All(char.IsAsciiDigit);
    }
}