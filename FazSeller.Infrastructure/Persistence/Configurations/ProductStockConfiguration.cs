using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class ProductStockConfiguration : IEntityTypeConfiguration<ProductStock>
    {
        public void Configure(EntityTypeBuilder<ProductStock> builder)
        {
            // Evita que dos ventas simultáneas descuenten el mismo stock
            builder.Property(s => s.Quantity).IsConcurrencyToken();

            builder.HasIndex(s => new { s.ProductId, s.WarehouseId }).IsUnique();

            builder.HasOne<Product>()
                .WithMany(p => p.Stocks)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Warehouse);
        }
    }
}