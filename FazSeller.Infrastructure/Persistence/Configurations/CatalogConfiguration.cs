using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FazSeller.Infrastructure.Persistence.Configurations
{
    public class CatalogConfiguration : IEntityTypeConfiguration<Catalog>
    {
        public void Configure(EntityTypeBuilder<Catalog> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.TemplateCode).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Title).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Subtitle).HasMaxLength(200);
            builder.Property(c => c.ContactPhone).HasMaxLength(30);
            builder.Property(c => c.ContactEmail).HasMaxLength(150);
            builder.Property(c => c.Website).HasMaxLength(200);
            builder.Property(c => c.PrimaryColor).HasMaxLength(7);
            builder.Property(c => c.SecondaryColor).HasMaxLength(7);
            builder.Property(c => c.AccentColor).HasMaxLength(7);
            builder.Property(c => c.BackgroundImageUrl).HasMaxLength(1000);
            builder.Ignore(c => c.HasCustomColors);

            builder.HasIndex(c => new { c.CompanyId, c.Name }).IsUnique();
        }
    }

    public class CatalogCategoryConfiguration : IEntityTypeConfiguration<CatalogCategory>
    {
        public void Configure(EntityTypeBuilder<CatalogCategory> builder)
        {
            builder.HasKey(c => new { c.CatalogId, c.CategoryId });

            builder.HasOne<Catalog>()
                .WithMany(c => c.Categories)
                .HasForeignKey(c => c.CatalogId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Category)
                .WithMany()
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class CatalogProductConfiguration : IEntityTypeConfiguration<CatalogProduct>
    {
        public void Configure(EntityTypeBuilder<CatalogProduct> builder)
        {
            builder.HasKey(p => new { p.CatalogId, p.ProductId });

            builder.HasOne<Catalog>()
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CatalogId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Product)
                .WithMany()
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class CatalogGenerationConfiguration : IEntityTypeConfiguration<CatalogGeneration>
    {
        public void Configure(EntityTypeBuilder<CatalogGeneration> builder)
        {
            builder.Property(g => g.CatalogName).IsRequired().HasMaxLength(100);
            builder.Property(g => g.TemplateCode).IsRequired().HasMaxLength(50);
            builder.Property(g => g.Error).HasMaxLength(500);

            // El historial cuenta para el límite del plan: no se borra con el catálogo
            builder.HasOne(g => g.Catalog)
                .WithMany()
                .HasForeignKey(g => g.CatalogId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(g => new { g.CompanyId, g.CreatedAt });
        }
    }
}
