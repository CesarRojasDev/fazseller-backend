using System.Net.Mail;
using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    // Configuración de un catálogo. Los productos se leen al generarlo, con sus precios actuales.
    public class Catalog : AuditableEntity
    {
        // Tope técnico del servicio PDF. El plan puede fijar uno menor.
        public const int MaxProducts = 500;

        public long CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string TemplateCode { get; private set; } = string.Empty;

        public string Title { get; private set; } = string.Empty;
        public string? Subtitle { get; private set; }
        public string? ContactPhone { get; private set; }
        public string? ContactEmail { get; private set; }
        public string? Website { get; private set; }
        public bool ShowPrices { get; private set; } = true;
        public bool ShowSku { get; private set; } = true;
        public bool ShowDescription { get; private set; } = true;

        public string? PrimaryColor { get; private set; }
        public string? SecondaryColor { get; private set; }
        public string? AccentColor { get; private set; }
        public string? BackgroundImageUrl { get; private set; }

        public CatalogSelection Selection { get; private set; } = CatalogSelection.AllProducts;
        public bool OnlyInStock { get; private set; }

        public Company Company { get; private set; } = null!;

        private readonly List<CatalogCategory> _categories = new();
        public IReadOnlyCollection<CatalogCategory> Categories => _categories;

        private readonly List<CatalogProduct> _products = new();
        public IReadOnlyCollection<CatalogProduct> Products => _products;

        public bool HasCustomColors => PrimaryColor is not null || SecondaryColor is not null || AccentColor is not null;

        private Catalog() { }

        public static Catalog Create(long companyId, CatalogSpecification spec)
        {
            if (companyId <= 0) throw new ArgumentException("El CompanyId es inválido.");

            var catalog = new Catalog { CompanyId = companyId };
            catalog.Configure(spec);
            catalog.UpdatedAt = null;
            return catalog;
        }

        // Para cambiar un catálogo guardado, cargar antes Categories y Products
        public void Configure(CatalogSpecification spec)
        {
            var template = CatalogTemplate.Find(spec.TemplateCode)
                ?? throw new ArgumentException("La plantilla no existe.");
            if (!Enum.IsDefined(spec.Selection))
                throw new ArgumentException("La forma de elegir los productos es inválida.");

            var categoryIds = spec.Selection == CatalogSelection.Categories
                ? spec.CategoryIds.Distinct().ToList() : [];
            var productIds = spec.Selection == CatalogSelection.Products
                ? spec.ProductIds.Distinct().ToList() : [];

            if (spec.Selection == CatalogSelection.Categories && categoryIds.Count == 0)
                throw new ArgumentException("Elige al menos una categoría.");
            if (spec.Selection == CatalogSelection.Products && productIds.Count == 0)
                throw new ArgumentException("Elige al menos un producto.");
            if (productIds.Count > MaxProducts)
                throw new ArgumentException($"Un catálogo admite hasta {MaxProducts} productos.");

            Name = Required(spec.Name, 100, "El nombre");
            TemplateCode = template.Code;
            Title = Required(spec.Title, 100, "El título");
            Subtitle = Optional(spec.Subtitle, 200, "El subtítulo");
            ContactPhone = Optional(spec.ContactPhone, 30, "El teléfono");
            ContactEmail = Email(spec.ContactEmail);
            Website = Optional(spec.Website, 200, "El sitio web");
            ShowPrices = spec.ShowPrices;
            ShowSku = spec.ShowSku;
            ShowDescription = spec.ShowDescription;
            PrimaryColor = Color(spec.PrimaryColor);
            SecondaryColor = Color(spec.SecondaryColor);
            AccentColor = Color(spec.AccentColor);
            BackgroundImageUrl = ImageUrl(spec.BackgroundImageUrl);
            Selection = spec.Selection;
            OnlyInStock = spec.OnlyInStock;

            _categories.RemoveAll(c => !categoryIds.Contains(c.CategoryId));
            foreach (var id in categoryIds.Where(id => _categories.All(c => c.CategoryId != id)))
                _categories.Add(CatalogCategory.Create(id));

            _products.RemoveAll(p => !productIds.Contains(p.ProductId));
            for (var position = 0; position < productIds.Count; position++)
            {
                var product = _products.FirstOrDefault(p => p.ProductId == productIds[position]);
                if (product is null)
                    _products.Add(CatalogProduct.Create(productIds[position], position));
                else
                    product.MoveTo(position);
            }

            UpdatedAt = DateTime.UtcNow;
        }

        private static string Required(string? value, int maxLength, string field) =>
            Optional(value, maxLength, field) ?? throw new ArgumentException($"{field} es obligatorio.");

        private static string? Optional(string? value, int maxLength, string field)
        {
            value = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            if (value?.Length > maxLength)
                throw new ArgumentException($"{field} no puede superar los {maxLength} caracteres.");
            return value;
        }

        private static string? Email(string? value)
        {
            value = Optional(value, 150, "El correo");
            if (value is not null && (!MailAddress.TryCreate(value, out var address) || address.Address != value))
                throw new ArgumentException("El correo de contacto no es válido.");
            return value;
        }

        private static string? Color(string? value)
        {
            value = Optional(value, 7, "El color")?.ToUpperInvariant();
            if (value is not null && (value.Length != 7 || value[0] != '#' || !value.Skip(1).All(char.IsAsciiHexDigit)))
                throw new ArgumentException("El color debe tener el formato #RRGGBB.");
            return value;
        }

        private static string? ImageUrl(string? value)
        {
            value = Optional(value, 1000, "La imagen de portada");
            if (value is not null && (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps))
                throw new ArgumentException("La imagen de portada debe ser una dirección https.");
            return value;
        }
    }
}
