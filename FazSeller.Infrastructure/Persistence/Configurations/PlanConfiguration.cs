
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasIndex(p => p.Code).IsUnique();
            builder.Property(p => p.ExcelImport).HasConversion<string>().HasMaxLength(20);
            builder.Property(p => p.Templates).HasConversion<string>().HasMaxLength(20);
            builder.Property(p => p.Customization).HasConversion<string>().HasMaxLength(20);
        }
    }
}