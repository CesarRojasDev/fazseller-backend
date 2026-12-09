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
        public DbSet<ProductHistory> ProductHistories => Set<ProductHistory>();
        public DbSet<Execution> Executions => Set<Execution>();
        public DbSet<ExecutionDetail> ExecutionDetails => Set<ExecutionDetail>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Plan> Plans => Set<Plan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica automáticamente todas las clases IEntityTypeConfiguration<T>
            // que existan en este assembly (carpeta Persistence/Configurations).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}