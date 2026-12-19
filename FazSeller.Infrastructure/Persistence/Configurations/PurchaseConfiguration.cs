using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
    {
        public void Configure(EntityTypeBuilder<Purchase> builder)
        {
            builder.Property(p => p.Status).IsConcurrencyToken();

            builder.Property(p => p.Subtotal).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Discount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.TaxableBase).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Igv).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Total).HasColumnType("decimal(18,2)");

            builder.Property(p => p.DocumentNumber).HasMaxLength(30);
            builder.Property(p => p.Notes).HasMaxLength(500);

            // Evita compras duplicadas; solo aplica cuando hay número de documento
            builder.HasIndex(p => new { p.CompanyId, p.SupplierId, p.DocumentType, p.DocumentNumber })
                .IsUnique()
                .HasFilter("document_number IS NOT NULL");
        }
    }
}