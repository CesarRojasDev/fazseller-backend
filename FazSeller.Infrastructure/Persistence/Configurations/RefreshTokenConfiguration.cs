using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            // SHA-256 en hexadecimal: el token original nunca se guarda
            builder.Property(t => t.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(t => t.TokenHash)
                .IsUnique();

            builder.HasIndex(t => t.SessionId);

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
