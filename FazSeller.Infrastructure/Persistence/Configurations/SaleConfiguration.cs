using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class SaleConfiguration : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            // Evita que dos requests anulen/modifiquen la misma venta a la vez
            builder.Property(s => s.Status).IsConcurrencyToken();
            builder.Property(s => s.Notes).HasMaxLength(500);
            builder.HasIndex(s => new { s.CompanyId, s.SoldAt });
            builder.HasIndex(s => new { s.CompanyId, s.CustomerId });

            builder.Property(s => s.PlatformOrderNumber).HasMaxLength(60);

            // Evita registrar dos veces la misma orden. Una venta anulada libera su número.
            builder.HasIndex(s => new { s.PlatformAccountId, s.PlatformOrderNumber })
                .IsUnique()
                .HasFilter("platform_order_number IS NOT NULL AND status <> 'Cancelled'");

            builder.HasOne(s => s.PlatformAccount)
                .WithMany()
                .HasForeignKey(s => s.PlatformAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Venta de origen (cambios de producto)
            builder.HasOne<Sale>()
                .WithMany()
                .HasForeignKey(s => s.ParentSaleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Documents)
                .WithOne()
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}