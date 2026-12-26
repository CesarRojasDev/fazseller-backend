using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class PlatformPricingRuleConfiguration : IEntityTypeConfiguration<PlatformPricingRule>
    {
        public void Configure(EntityTypeBuilder<PlatformPricingRule> builder)
        {
            builder.Property(r => r.CommissionPercent).HasPrecision(5, 2);
            builder.Property(r => r.MarginPercent).HasPrecision(5, 2);

            builder.HasOne(r => r.Category)
                .WithMany()
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => new { r.PlatformAccountId, r.CategoryId }).IsUnique();

            // Una sola regla general por cuenta
            builder.HasIndex(r => r.PlatformAccountId)
                .IsUnique()
                .HasFilter("category_id IS NULL")
                .HasDatabaseName("ix_platform_pricing_rules_platform_account_id_default");
        }
    }
}
