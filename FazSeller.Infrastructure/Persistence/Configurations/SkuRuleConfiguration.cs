using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class SkuRuleConfiguration : IEntityTypeConfiguration<SkuRule>
    {
        public void Configure(EntityTypeBuilder<SkuRule> builder)
        {
            builder.Property(r => r.Prefix).HasMaxLength(10);
            builder.Property(r => r.Separator).IsRequired().HasMaxLength(1);

            builder.HasOne(r => r.Category)
                .WithMany()
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => new { r.CompanyId, r.Prefix }).IsUnique();
            builder.HasIndex(r => r.CategoryId).IsUnique();

            // Una sola regla por defecto por empresa
            builder.HasIndex(r => r.CompanyId)
                .IsUnique()
                .HasFilter("category_id IS NULL")
                .HasDatabaseName("ix_sku_rules_company_id_default");
        }
    }
}
