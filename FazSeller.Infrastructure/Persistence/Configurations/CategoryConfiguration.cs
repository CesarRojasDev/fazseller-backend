using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Attributes).IsRequired().HasJsonbConversion("[]");

            builder.HasIndex(c => new { c.CompanyId, c.Name }).IsUnique();

            // Una sola categoría principal por empresa
            builder.HasIndex(c => c.CompanyId)
                .IsUnique()
                .HasFilter("is_default")
                .HasDatabaseName("ix_categories_company_id_default");
        }
    }
}
