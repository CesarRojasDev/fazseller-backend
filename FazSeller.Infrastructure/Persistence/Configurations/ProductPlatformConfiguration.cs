
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class ProductPlatformConfiguration : IEntityTypeConfiguration<ProductPlatform>
    {
        public void Configure(EntityTypeBuilder<ProductPlatform> builder)
        {
            builder.Property(pp => pp.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
        }
    }
}
