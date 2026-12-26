using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class PlatformAccountConfiguration : IEntityTypeConfiguration<PlatformAccount>
    {
        public void Configure(EntityTypeBuilder<PlatformAccount> builder)
        {
            builder.Property(a => a.SellerRuc).HasMaxLength(11);
            builder.Property(a => a.SellerLegalName).HasMaxLength(200);

            builder.HasOne(a => a.Warehouse)
                .WithMany()
                .HasForeignKey(a => a.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
