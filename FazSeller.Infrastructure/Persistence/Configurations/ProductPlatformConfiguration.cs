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
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(pp => pp.PriceMode)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(pp => pp.ListingUrl).HasMaxLength(500);

            // Una sola publicación del producto por cuenta
            builder.HasIndex(pp => new { pp.ProductId, pp.PlatformAccountId }).IsUnique();
        }
    }
}
