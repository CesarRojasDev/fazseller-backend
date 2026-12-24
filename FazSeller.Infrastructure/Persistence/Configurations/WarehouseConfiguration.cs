using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.Property(w => w.Name).IsRequired().HasMaxLength(100);
            builder.Property(w => w.Address).HasMaxLength(250);

            builder.HasIndex(w => new { w.CompanyId, w.Name }).IsUnique();
        }
    }
}