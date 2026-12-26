using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Category : EntityBase
    {
        public const string DefaultName = "General";
        public const int MaxAttributes = 5;

        public long CompanyId { get; private set; }
        public string Name { get; private set; } = null!;
        public bool IsDefault { get; private set; }
        public bool IsActive { get; private set; } = true;
        public IReadOnlyList<CategoryAttribute> Attributes { get; private set; } = [];   // jsonb
        public Company Company { get; private set; } = null!;

        private Category() { }

        public static Category Create(long companyId, string name)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var category = new Category { CompanyId = companyId };
            category.Rename(name);
            category.UpdatedAt = null;
            return category;
        }

        // Categoría inicial de una empresa nueva, que todavía no tiene Id
        public static Category CreateDefault(Company company) =>
            new() { Company = company, Name = DefaultName, IsDefault = true };

        public void Rename(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("El nombre es obligatorio.");
            if (name.Trim().Length > 100) throw new ArgumentException("El nombre es muy largo.");

            Name = name.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        // Reemplaza la lista completa. Sin Key es un atributo nuevo; con Key, uno que ya existe.
        // Quitar un atributo no borra los valores guardados en los productos.
        public void SetAttributes(IReadOnlyList<CategoryAttributeInput> inputs)
        {
            if (inputs.Count > MaxAttributes)
                throw new ArgumentException($"Una categoría admite hasta {MaxAttributes} atributos.");

            var current = Attributes.ToDictionary(a => a.Key);
            var usedKeys = current.Keys.ToHashSet();
            var result = new List<CategoryAttribute>(inputs.Count);

            foreach (var input in inputs)
            {
                var label = CategoryAttribute.CleanLabel(input.Label);
                string key;

                if (string.IsNullOrWhiteSpace(input.Key))
                {
                    key = CategoryAttribute.BuildKey(label, usedKeys);
                }
                else
                {
                    key = input.Key;
                    if (!current.TryGetValue(key, out var existing))
                        throw new ArgumentException($"El atributo '{key}' no existe en esta categoría. Para uno nuevo, no envíes 'key'.");
                    if (existing.Type != input.Type)
                        throw new ArgumentException($"No se puede cambiar el tipo de '{existing.Label}'. Quítalo y crea otro.");
                }

                usedKeys.Add(key);
                result.Add(CategoryAttribute.Create(
                    key, label, input.Type, input.Options, input.MaxLength, input.Unit));
            }

            if (result.DistinctBy(a => a.Key).Count() != result.Count
                || result.DistinctBy(a => a.Label, StringComparer.OrdinalIgnoreCase).Count() != result.Count)
                throw new ArgumentException("Hay atributos repetidos.");

            Attributes = result;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddAttributeOption(string key, string? option)
        {
            var attribute = Attributes.FirstOrDefault(a => a.Key == key)
                ?? throw new ArgumentException($"El atributo '{key}' no existe en esta categoría.");
            var updated = attribute.WithOption(option);

            Attributes = Attributes.Select(a => a.Key == key ? updated : a).ToList();
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (IsDefault) throw new InvalidOperationException("No se puede desactivar la categoría principal.");

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public sealed record CategoryAttributeInput(
        string? Key,
        string? Label,
        AttributeType Type,
        IReadOnlyList<string>? Options = null,
        int? MaxLength = null,
        string? Unit = null);
}
