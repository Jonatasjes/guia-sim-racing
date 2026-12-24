using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class SellerConfiguration : IEntityTypeConfiguration<Seller>
{
    public void Configure(EntityTypeBuilder<Seller> builder)
    {
        builder.ToTable("Sellers");

        builder.Property(seller => seller.Name).HasMaxLength(100);
        builder.Property(seller => seller.WebsiteUrl).HasMaxLength(500);
        builder.Property(seller => seller.Type).HasConversion<string>().HasMaxLength(20);
    }
}

internal class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("Listings");

        builder.HasIndex(listing => new { listing.ProductId, listing.SellerId, listing.Url }).IsUnique();
        builder.Property(listing => listing.Url).HasMaxLength(1000);
        builder.Property(listing => listing.AffiliateUrl).HasMaxLength(1000);
        builder.Property(listing => listing.SellerProductCode).HasMaxLength(100);
        builder.Property(listing => listing.LastError).HasMaxLength(500);

        // Excluir um produto leva junto os anúncios e o histórico de preços dele.
        builder.HasOne(listing => listing.Product)
            .WithMany()
            .HasForeignKey(listing => listing.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(listing => listing.Seller)
            .WithMany()
            .HasForeignKey(listing => listing.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(listing => listing.Prices)
            .WithOne(price => price.Listing)
            .HasForeignKey(price => price.ListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal class PriceSnapshotConfiguration : IEntityTypeConfiguration<PriceSnapshot>
{
    public void Configure(EntityTypeBuilder<PriceSnapshot> builder)
    {
        builder.ToTable("PriceSnapshots");

        builder.Property(price => price.CashPrice).HasPrecision(10, 2);
        builder.Property(price => price.InstallmentPrice).HasPrecision(10, 2);
        builder.Property(price => price.ShippingPrice).HasPrecision(10, 2);
        builder.Property(price => price.SoldBy).HasMaxLength(100);
    }
}
