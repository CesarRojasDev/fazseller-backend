using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.Property(c => c.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(c => c.Currency)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();

            // Fiscal data (all optional until invoicing is enabled)
            builder.Property(c => c.Ruc)
                .HasMaxLength(11);

            builder.Property(c => c.LegalName).HasMaxLength(250);
            builder.Property(c => c.FiscalAddress).HasMaxLength(300);

            builder.Property(c => c.Ubigeo)
                .HasMaxLength(6);

            builder.Property(c => c.TaxRegime)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.FiscalStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Two companies cannot share a RUC, but any number can have none.
            // PostgreSQL treats NULLs as distinct in a unique index, so no filter is needed.
            builder.HasIndex(c => c.Ruc)
                .IsUnique();

            // Computed from FiscalStatus and fiscal data, never stored
            builder.Ignore(c => c.CanInvoice);
        }
    }
}