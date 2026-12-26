using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class ComparisonConfiguration : IEntityTypeConfiguration<Comparison>
{
    public void Configure(EntityTypeBuilder<Comparison> builder)
    {
        builder.ToTable("Comparisons");

        builder.Property(comparison => comparison.Slug).HasMaxLength(150);
        builder.HasIndex(comparison => comparison.Slug).IsUnique();
        builder.Property(comparison => comparison.Title).HasMaxLength(200);
        builder.Property(comparison => comparison.Summary).HasMaxLength(500);
        builder.Property(comparison => comparison.YoutubeUrl).HasMaxLength(500);
        builder.Property(comparison => comparison.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(comparison => comparison.Products)
            .WithOne(comparisonProduct => comparisonProduct.Comparison)
            .HasForeignKey(comparisonProduct => comparisonProduct.ComparisonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal class ComparisonProductConfiguration : IEntityTypeConfiguration<ComparisonProduct>
{
    public void Configure(EntityTypeBuilder<ComparisonProduct> builder)
    {
        builder.ToTable("ComparisonProducts");

        builder.HasKey(comparisonProduct => new { comparisonProduct.ComparisonId, comparisonProduct.ProductId });

        // Excluir um produto tira ele das comparações, sem excluir a comparação.
        builder.HasOne(comparisonProduct => comparisonProduct.Product)
            .WithMany()
            .HasForeignKey(comparisonProduct => comparisonProduct.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
