
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class ExecutionDetailConfiguration : IEntityTypeConfiguration<ExecutionDetail>
    {
        public void Configure(EntityTypeBuilder<ExecutionDetail> builder)
        {
            builder.Property(ed => ed.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
        }
    }
}
