using FluentMigrator;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_SETUPS, "Creating the Setups and SetupProducts tables")]
public class Version0000018 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Setups")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Setups").NotNullable()
            .WithColumn("Slug").AsString(150).NotNullable()
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Summary").AsString(500).Nullable()
            .WithColumn("Content").AsCustom("text").Nullable()
            .WithColumn("Status").AsString(20).NotNullable().WithDefaultValue("Draft")
            .WithColumn("Platforms").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("ProductCount").AsInt16().NotNullable()
            .WithColumn("UpdatedAt").AsCustom("timestamp with time zone").NotNullable();

        Create.Index("IX_Setups_Slug").OnTable("Setups").OnColumn("Slug").Unique();

        Create.Table("SetupProducts")
            .WithColumn("SetupId").AsGuid().NotNullable().PrimaryKey("PK_SetupProducts")
                .ForeignKey("FK_SetupProducts_Setups_SetupId", "Setups", "Id").OnDelete(Rule.Cascade)
            .WithColumn("ProductId").AsGuid().NotNullable().PrimaryKey("PK_SetupProducts")
                .ForeignKey("FK_SetupProducts_Products_ProductId", "Products", "Id").OnDelete(Rule.Cascade)
            .WithColumn("DisplayOrder").AsInt16().NotNullable();

        Create.Index("IX_SetupProducts_ProductId").OnTable("SetupProducts").OnColumn("ProductId");
    }
}
