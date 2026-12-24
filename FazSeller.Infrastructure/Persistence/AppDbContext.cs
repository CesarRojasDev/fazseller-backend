using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Platform> Platforms => Set<Platform>();
        public DbSet<PlatformAccount> PlatformAccounts => Set<PlatformAccount>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductPlatform> ProductPlatforms => Set<ProductPlatform>();
        public DbSet<Execution> Executions => Set<Execution>();
        public DbSet<ExecutionDetail> ExecutionDetails => Set<ExecutionDetail>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();
        public DbSet<SalePayment> SalePayments => Set<SalePayment>();
        public DbSet<SaleDocument> SaleDocuments => Set<SaleDocument>();
        public DbSet<PurchasePayment> PurchasePayments => Set<PurchasePayment>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<ProductStock> ProductStocks => Set<ProductStock>();

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Todos los enums se guardan como texto (Completed, Cash, Boleta...)
            configurationBuilder.Properties<Enum>()
                .HaveConversion<string>()
                .HaveMaxLength(30);

            // Todos los decimales con 2 decimales, salvo que una configuración diga otra cosa
            configurationBuilder.Properties<decimal>()
                .HavePrecision(18, 2);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica automáticamente todas las clases IEntityTypeConfiguration<T>
            // que existan en este assembly (carpeta Persistence/Configurations).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}