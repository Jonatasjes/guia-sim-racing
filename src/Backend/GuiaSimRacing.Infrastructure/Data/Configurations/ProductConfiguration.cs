using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.Data.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", table =>
            table.HasCheckConstraint(
                "CK_Products_Tier",
                "tier IN ('entry', 'intermediate', 'professional')"));

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(product => product.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Brand)
            .HasColumnName("brand")
            .HasMaxLength(100);

        builder.Property(product => product.Model)
            .HasColumnName("model")
            .HasMaxLength(150);

        builder.Property(product => product.Category)
            .HasColumnName("category")
            .HasMaxLength(100);

        builder.Property(product => product.Tier)
            .HasColumnName("tier")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(product => product.ReviewContent)
            .HasColumnName("review_content")
            .HasColumnType("text");

        builder.Property(product => product.YoutubeUrl)
            .HasColumnName("youtube_url")
            .HasColumnType("text");
    }
}
