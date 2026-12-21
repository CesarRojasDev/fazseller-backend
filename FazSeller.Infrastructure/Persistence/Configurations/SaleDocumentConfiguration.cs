using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class SaleDocumentConfiguration : IEntityTypeConfiguration<SaleDocument>
    {
        public void Configure(EntityTypeBuilder<SaleDocument> builder)
        {
            // Evita anular dos veces el mismo comprobante
            builder.Property(d => d.Status).IsConcurrencyToken();
            builder.Property(d => d.Series).HasMaxLength(10);
            builder.Property(d => d.DocumentNumber).HasMaxLength(30);
            builder.Property(d => d.CustomerDocumentNumber).HasMaxLength(11);
            builder.Property(d => d.Reason).HasMaxLength(250);

            builder.Ignore(d => d.IsNote);

            // Evita correlativos duplicados si dos cajas emiten a la vez
            builder.HasIndex(d => new { d.CompanyId, d.Series, d.Correlative }).IsUnique();

            // Nota de crédito/débito -> comprobante que modifica
            builder.HasOne<SaleDocument>()
                .WithMany()
                .HasForeignKey(d => d.ReferenceDocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}