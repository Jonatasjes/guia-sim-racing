using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_PRODUCTS, "Creating Products table")]
public class Version0000001 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Products")
            .WithColumn("Id").AsGuid().PrimaryKey().NotNullable()
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Brand").AsString(100).Nullable()
            .WithColumn("Model").AsString(150).Nullable()
            .WithColumn("Category").AsString(100).Nullable()
            .WithColumn("Tier").AsString(20).NotNullable()
            .WithColumn("ReviewContent").AsCustom("text").Nullable()
            .WithColumn("YoutubeUrl").AsCustom("text").Nullable();

        Execute.Sql(@"ALTER TABLE ""Products"" ADD CONSTRAINT ""CK_Products_Tier"" CHECK (""Tier"" IN ('Entry', 'Intermediate', 'Professional'));");
    }
}
