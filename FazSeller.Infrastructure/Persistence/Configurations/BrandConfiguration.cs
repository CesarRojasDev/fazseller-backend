using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Code).IsRequired().HasMaxLength(Brand.MaxCodeLength);

            builder.HasIndex(b => new { b.CompanyId, b.Name }).IsUnique();
            builder.HasIndex(b => new { b.CompanyId, b.Code }).IsUnique();
        }
    }
}
