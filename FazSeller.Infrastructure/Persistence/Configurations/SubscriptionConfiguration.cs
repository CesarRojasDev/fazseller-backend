using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.Property(s => s.Status)
                .HasMaxLength(20)
                .IsRequired();

            // Una empresa puede tener muchas suscripciones (historial)
            builder.HasOne(s => s.Company)
                .WithMany(c => c.Subscriptions)
                .HasForeignKey(s => s.CompanyId);

            // ...pero solo una activa
            builder.HasIndex(s => s.CompanyId)
                .IsUnique()
                .HasFilter("status = 'Active'");
        }
    }
}