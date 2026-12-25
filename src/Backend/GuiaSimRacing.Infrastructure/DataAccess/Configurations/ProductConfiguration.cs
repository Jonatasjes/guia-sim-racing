using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.Property(product => product.Sku).HasMaxLength(60);
        builder.HasIndex(product => product.Sku).IsUnique();
        builder.Property(product => product.Name).HasMaxLength(200);
        builder.Property(product => product.Slug).HasMaxLength(ProductSlug.MAX_LENGTH);
        builder.HasIndex(product => product.Slug).IsUnique();
        builder.Property(product => product.Brand).HasMaxLength(60);
        builder.Property(product => product.Model).HasMaxLength(120);
        builder.Property(product => product.Series).HasMaxLength(60);
        builder.Property(product => product.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(product => product.ProductType).HasConversion<string>().HasMaxLength(20);
        builder.Property(product => product.Url).HasMaxLength(500);
        builder.Property(product => product.ImageUrls).HasColumnType("text[]");
        builder.Property(product => product.WeightKg).HasPrecision(6, 2);
        builder.Property(product => product.TargetLevel).HasConversion<string>().HasMaxLength(20);
        builder.Property(product => product.LevelNotes).HasMaxLength(300);
        builder.Property(product => product.YoutubeUrl).HasMaxLength(500);

        builder.HasMany(product => product.Components)
            .WithOne(productComponent => productComponent.Product)
            .HasForeignKey(productComponent => productComponent.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal class ProductComponentConfiguration : IEntityTypeConfiguration<ProductComponent>
{
    public void Configure(EntityTypeBuilder<ProductComponent> builder)
    {
        builder.ToTable("ProductComponents");

        builder.HasKey(productComponent => new { productComponent.ProductId, productComponent.ComponentId });

        builder.HasOne(productComponent => productComponent.Component)
            .WithMany()
            .HasForeignKey(productComponent => productComponent.ComponentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
