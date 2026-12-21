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