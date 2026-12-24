using FluentMigrator;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLES_PRICES, "Creating the Sellers, Listings and PriceSnapshots tables")]
public class Version0000010 : ForwardOnlyMigration
{
    public override void Up()
    {
        CreateSellers();
        CreateListings();
        CreatePriceSnapshots();
    }

    private void CreateSellers()
    {
        Create.Table("Sellers")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Sellers").NotNullable()
            .WithColumn("Name").AsString(100).NotNullable()
            .WithColumn("WebsiteUrl").AsString(500).Nullable()
            .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true);

        // "KaBuM" e "Kabum" são a mesma loja.
        Execute.Sql(@"CREATE UNIQUE INDEX ""IX_Sellers_Name"" ON ""Sellers"" (lower(""Name""));");
    }

    private void CreateListings()
    {
        Create.Table("Listings")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Listings").NotNullable()
            .WithColumn("ProductId").AsGuid().NotNullable()
                .ForeignKey("FK_Listings_Products_ProductId", "Products", "Id").OnDelete(Rule.Cascade)
            .WithColumn("SellerId").AsGuid().NotNullable()
                .ForeignKey("FK_Listings_Sellers_SellerId", "Sellers", "Id").OnDelete(Rule.None)
            .WithColumn("Url").AsString(1000).NotNullable()
            .WithColumn("SellerProductCode").AsString(100).Nullable()
            .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("LastErrorAt").AsCustom("timestamp with time zone").Nullable()
            .WithColumn("LastError").AsString(500).Nullable();

        Create.Index("IX_Listings_Product_Seller_Url").OnTable("Listings")
            .OnColumn("ProductId").Ascending()
            .OnColumn("SellerId").Ascending()
            .OnColumn("Url").Ascending()
            .WithOptions().Unique();
        Create.Index("IX_Listings_SellerId").OnTable("Listings").OnColumn("SellerId");
    }

    private void CreatePriceSnapshots()
    {
        Create.Table("PriceSnapshots")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_PriceSnapshots").NotNullable()
            .WithColumn("ListingId").AsGuid().NotNullable()
                .ForeignKey("FK_PriceSnapshots_Listings_ListingId", "Listings", "Id").OnDelete(Rule.Cascade)
            .WithColumn("CollectedAt").AsCustom("timestamp with time zone").NotNullable()
            .WithColumn("CashPrice").AsDecimal(10, 2).NotNullable()
            .WithColumn("InstallmentPrice").AsDecimal(10, 2).Nullable()
            .WithColumn("InstallmentCount").AsInt16().Nullable()
            .WithColumn("ShippingPrice").AsDecimal(10, 2).Nullable()
            .WithColumn("InStock").AsBoolean().NotNullable()
            .WithColumn("IsConfirmed").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_PriceSnapshots_Listing_CollectedAt").OnTable("PriceSnapshots")
            .OnColumn("ListingId").Ascending()
            .OnColumn("CollectedAt").Descending();

        Execute.Sql(@"
            ALTER TABLE ""PriceSnapshots"" ADD CONSTRAINT ""CK_PriceSnapshots_CashPrice"" CHECK (""CashPrice"" > 0);
            ALTER TABLE ""PriceSnapshots"" ADD CONSTRAINT ""CK_PriceSnapshots_Installments"" CHECK ((""InstallmentPrice"" IS NULL) = (""InstallmentCount"" IS NULL));");
    }
}
