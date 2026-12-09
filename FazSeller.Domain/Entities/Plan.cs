using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Plan : EntityBase
    {
        public string Name { get; private set; } = string.Empty;
        public string Code { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int MaxPlatformAccounts { get; private set; }
        public int MaxProductsPerUpdate { get; private set; }
        public int MaxUsers { get; private set; }
        public int MaxProducts { get; private set; }
        public int MaxExecutionsPerDay { get; private set; }
        public bool HasAutomaticSync { get; private set; }
        public bool HasExcelImport { get; private set; }
        public bool IsActive { get; private set; } = true;
        public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

        private Plan() { }

        private Plan(
            string name,
            string code,
            decimal price,
            int maxPlatformAccounts,
            int maxProductsPerUpdate,
            int maxUsers,
            int maxProducts,
            int maxExecutionsPerDay,
            bool hasAutomaticSync,
            bool hasExcelImport)
        {
            Name = name;
            Code = code;
            Price = price;
            MaxPlatformAccounts = maxPlatformAccounts;
            MaxProductsPerUpdate = maxProductsPerUpdate;
            MaxUsers = maxUsers;
            MaxProducts = maxProducts;
            MaxExecutionsPerDay = maxExecutionsPerDay;
            HasAutomaticSync = hasAutomaticSync;
            HasExcelImport = hasExcelImport;
        }

        public static Plan Create(
            string name,
            string code,
            decimal price,
            int maxPlatformAccounts,
            int maxProductsPerUpdate,
            int maxUsers,
            int maxProducts,
            int maxExecutionsPerDay,
            bool hasAutomaticSync = false,
            bool hasExcelImport = false)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code is required.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (maxPlatformAccounts < 0 || maxProductsPerUpdate < 0 || maxUsers < 0 ||
                maxProducts < 0 || maxExecutionsPerDay < 0)
                throw new ArgumentException("Plan limits cannot be negative.");

            return new Plan(
                name,
                code,
                price,
                maxPlatformAccounts,
                maxProductsPerUpdate,
                maxUsers,
                maxProducts,
                maxExecutionsPerDay,
                hasAutomaticSync,
                hasExcelImport);
        }

        public void Update(
            string name,
            decimal price,
            int maxPlatformAccounts,
            int maxProductsPerUpdate,
            int maxUsers,
            int maxProducts,
            int maxExecutionsPerDay,
            bool hasAutomaticSync,
            bool hasExcelImport)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nombre es requerido.");

            if (price < 0)
                throw new ArgumentException("Precio no puede ser negativo.");

            if (maxPlatformAccounts < 0 || maxProductsPerUpdate < 0 || maxUsers < 0 ||
                maxProducts < 0 || maxExecutionsPerDay < 0)
                throw new ArgumentException("Los límites del plan no pueden ser negativos.");

            Name = name;
            Price = price;
            MaxPlatformAccounts = maxPlatformAccounts;
            MaxProductsPerUpdate = maxProductsPerUpdate;
            MaxUsers = maxUsers;
            MaxProducts = maxProducts;
            MaxExecutionsPerDay = maxExecutionsPerDay;
            HasAutomaticSync = hasAutomaticSync;
            HasExcelImport = hasExcelImport;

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