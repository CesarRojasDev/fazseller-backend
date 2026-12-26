using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class Plan : EntityBase
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public decimal MonthlyPrice { get; private set; }
        public decimal YearlyPrice { get; private set; }

        // Límites
        public int MaxProducts { get; private set; }
        public int MaxProductsPerUpdate { get; private set; }
        public int MaxPlatformAccounts { get; private set; }
        public int MaxUsers { get; private set; }
        public int MaxExecutionsPerDay { get; private set; }
        public int MaxCatalogsPerMonth { get; private set; }
        public int MaxSalesPerMonth { get; private set; }
        public int? MaxProductsPerCatalog { get; private set; }   // null = solo el tope técnico

        // Características
        public bool HasAutomaticSync { get; private set; }
        public bool HasBulkGeneration { get; private set; }
        public bool HasInvoicing { get; private set; }
        public bool HasPrioritySupport { get; private set; }
        public FeatureTier ExcelImport { get; private set; } = FeatureTier.None;
        public FeatureTier Templates { get; private set; } = FeatureTier.Basic;
        public FeatureTier Customization { get; private set; } = FeatureTier.None;

        public bool IsActive { get; private set; } = true;
        public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

        private Plan() { }

        public decimal GetPrice(BillingCycle cycle) =>
    cycle == BillingCycle.Yearly ? YearlyPrice : MonthlyPrice;

        public static string NormalizeCode(string code) =>
            string.IsNullOrWhiteSpace(code)
                ? throw new ArgumentException("El código es requerido.")
                : code.Trim().ToUpperInvariant();

        public static Plan Create(string code, PlanSpecification spec)
        {
            var normalizedCode = NormalizeCode(code);
            Validate(spec);

            var plan = new Plan { Code = normalizedCode };
            plan.Apply(spec);
            return plan;
        }

        public void Update(PlanSpecification spec)
        {
            Validate(spec);
            Apply(spec);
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

        private void Apply(PlanSpecification s)
        {
            Name = s.Name.Trim();
            MonthlyPrice = s.MonthlyPrice;
            YearlyPrice = s.YearlyPrice;
            MaxProducts = s.MaxProducts;
            MaxProductsPerUpdate = s.MaxProductsPerUpdate;
            MaxPlatformAccounts = s.MaxPlatformAccounts;
            MaxUsers = s.MaxUsers;
            MaxExecutionsPerDay = s.MaxExecutionsPerDay;
            MaxCatalogsPerMonth = s.MaxCatalogsPerMonth;
            MaxSalesPerMonth = s.MaxSalesPerMonth;
            MaxProductsPerCatalog = s.MaxProductsPerCatalog;
            HasAutomaticSync = s.HasAutomaticSync;
            HasBulkGeneration = s.HasBulkGeneration;
            HasInvoicing = s.HasInvoicing;
            HasPrioritySupport = s.HasPrioritySupport;
            ExcelImport = s.ExcelImport;
            Templates = s.Templates;
            Customization = s.Customization;
        }

        private static void Validate(PlanSpecification s)
        {
            if (string.IsNullOrWhiteSpace(s.Name))
                throw new ArgumentException("El nombre es requerido.");

            if (s.MonthlyPrice < 0 || s.YearlyPrice < 0)
                throw new ArgumentException("Los precios no pueden ser negativos.");

            // El precio anual no debería superar 12 meses pagados mes a mes.
            if (s.YearlyPrice > s.MonthlyPrice * 12)
                throw new ArgumentException("El precio anual no puede superar 12 veces el precio mensual.");

            if (s.MaxProducts < 0 || s.MaxProductsPerUpdate < 0 || s.MaxPlatformAccounts < 0 ||
                s.MaxExecutionsPerDay < 0 || s.MaxCatalogsPerMonth < 0 || s.MaxSalesPerMonth < 0)
                throw new ArgumentException("Los límites del plan no pueden ser negativos.");

            if (s.MaxProductsPerCatalog < 1)
                throw new ArgumentException("El límite de productos por catálogo debe ser mayor a cero.");

            if (s.MaxUsers < 1)
                throw new ArgumentException("El plan debe permitir al menos 1 usuario (el Owner).");
        }
    }
}