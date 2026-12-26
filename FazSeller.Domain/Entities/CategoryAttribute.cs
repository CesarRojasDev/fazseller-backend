using System.Text;
using System.Text.Json;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Un dato que la categoría pide en sus productos. Se guarda como JSON dentro de la categoría.
    public sealed record CategoryAttribute(
        string Key,                              // identifica el valor en los productos: nunca cambia
        string Label,
        AttributeType Type,
        IReadOnlyList<string>? Options = null,   // solo Select
        int? MaxLength = null,                   // solo Text
        string? Unit = null)                     // solo Number
    {
        public const int MaxOptions = 50;
        private const int MaxLabelLength = 50;
        private const int MaxOptionLength = 50;
        private const int MaxUnitLength = 20;
        private const int DefaultTextLength = 100;
        private const int MaxTextLength = 500;

        public static CategoryAttribute Create(
            string key, string? label, AttributeType type,
            IReadOnlyList<string>? options, int? maxLength, string? unit)
        {
            label = CleanLabel(label);
            if (!Enum.IsDefined(type)) throw new ArgumentException($"El tipo de '{label}' es inválido.");

            if (type == AttributeType.Text && maxLength is < 1 or > MaxTextLength)
                throw new ArgumentException($"El largo máximo de '{label}' debe estar entre 1 y {MaxTextLength}.");

            unit = string.IsNullOrWhiteSpace(unit) ? null : unit.Trim();
            if (unit?.Length > MaxUnitLength)
                throw new ArgumentException($"La unidad de '{label}' no puede superar los {MaxUnitLength} caracteres.");

            return new CategoryAttribute(
                key, label, type,
                type == AttributeType.Select ? CleanOptions(label, options) : null,
                type == AttributeType.Text ? maxLength ?? DefaultTextLength : null,
                type == AttributeType.Number ? unit : null);
        }

        public static string CleanLabel(string? label)
        {
            if (string.IsNullOrWhiteSpace(label)) throw new ArgumentException("El nombre del atributo es obligatorio.");
            if (label.Trim().Length > MaxLabelLength)
                throw new ArgumentException($"El nombre del atributo no puede superar los {MaxLabelLength} caracteres.");

            return label.Trim();
        }

        // "Dual SIM" -> dualSim
        public static string BuildKey(string label, IReadOnlySet<string> usedKeys)
        {
            var plain = new string(label
                .Normalize(NormalizationForm.FormD)
                .Where(c => c <= 127)
                .Select(c => char.IsAsciiLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ')
                .ToArray());

            var words = plain.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var start = words.Length == 0
                ? "atributo"
                : words[0] + string.Concat(words.Skip(1).Select(w => char.ToUpperInvariant(w[0]) + w[1..]));

            var key = start;
            for (var n = 2; usedKeys.Contains(key); n++)
                key = $"{start}{n}";

            return key;
        }

        public CategoryAttribute WithOption(string? option)
        {
            if (Type != AttributeType.Select)
                throw new ArgumentException($"'{Label}' no es una lista de opciones.");

            return this with { Options = CleanOptions(Label, [.. Options ?? [], option ?? string.Empty]) };
        }

        public bool HasValidType(JsonElement value) => Type switch
        {
            AttributeType.Number => value.ValueKind == JsonValueKind.Number,
            AttributeType.Boolean => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            _ => value.ValueKind == JsonValueKind.String
        };

        // Valor listo para guardar, o null si viene vacío.
        // El valor que el producto ya tenía se acepta aunque su opción se haya quitado de la categoría.
        public JsonElement? Normalize(JsonElement value, JsonElement? current)
        {
            if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                return null;

            if (!HasValidType(value))
                throw new ArgumentException(Type switch
                {
                    AttributeType.Number => $"'{Label}' debe ser un número.",
                    AttributeType.Boolean => $"'{Label}' debe ser verdadero o falso.",
                    _ => $"'{Label}' debe ser un texto."
                });

            if (Type == AttributeType.Boolean)
                return value;

            if (Type == AttributeType.Number)
                return value.TryGetDecimal(out _)
                    ? value
                    : throw new ArgumentException($"El número de '{Label}' es demasiado grande.");

            var text = value.GetString()!.Trim();
            if (text.Length == 0)
                return null;

            if (current is { ValueKind: JsonValueKind.String } && current.Value.GetString() == text)
                return current;

            if (Type == AttributeType.Text)
                return text.Length <= MaxLength
                    ? JsonSerializer.SerializeToElement(text)
                    : throw new ArgumentException($"'{Label}' no puede superar los {MaxLength} caracteres.");

            var option = Options?.FirstOrDefault(o => o.Equals(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new ArgumentException($"'{text}' no es una opción de '{Label}'.");
            return JsonSerializer.SerializeToElement(option);
        }

        private static List<string> CleanOptions(string label, IReadOnlyList<string>? options)
        {
            var clean = (options ?? []).Select(o => o?.Trim() ?? string.Empty).ToList();

            if (clean.Count == 0) throw new ArgumentException($"Agrega al menos una opción en '{label}'.");
            if (clean.Count > MaxOptions)
                throw new ArgumentException($"'{label}' admite hasta {MaxOptions} opciones.");
            if (clean.Any(o => o.Length is 0 or > MaxOptionLength))
                throw new ArgumentException($"Cada opción de '{label}' debe tener entre 1 y {MaxOptionLength} caracteres.");
            if (clean.Distinct(StringComparer.OrdinalIgnoreCase).Count() != clean.Count)
                throw new ArgumentException($"'{label}' tiene opciones repetidas.");

            return clean;
        }
    }
}
