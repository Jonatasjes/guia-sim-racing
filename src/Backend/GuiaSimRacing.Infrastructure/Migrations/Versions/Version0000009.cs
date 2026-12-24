using FluentMigrator;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_COMPARISONS, "Creating the Comparisons and ComparisonProducts tables")]
public class Version0000009 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Comparisons")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Comparisons").NotNullable()
            .WithColumn("Slug").AsString(150).NotNullable()
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Summary").AsString(500).Nullable()
            .WithColumn("Content").AsCustom("text").Nullable()
            .WithColumn("Status").AsString(20).NotNullable().WithDefaultValue("Draft")
            .WithColumn("UpdatedAt").AsCustom("timestamp with time zone").NotNullable();

        Create.Index("IX_Comparisons_Slug").OnTable("Comparisons").OnColumn("Slug").Unique();

        Create.Table("ComparisonProducts")
            .WithColumn("ComparisonId").AsGuid().NotNullable().PrimaryKey("PK_ComparisonProducts")
                .ForeignKey("FK_ComparisonProducts_Comparisons_ComparisonId", "Comparisons", "Id").OnDelete(Rule.Cascade)
            .WithColumn("ProductId").AsGuid().NotNullable().PrimaryKey("PK_ComparisonProducts")
                .ForeignKey("FK_ComparisonProducts_Products_ProductId", "Products", "Id").OnDelete(Rule.Cascade)
            .WithColumn("DisplayOrder").AsInt16().NotNullable();

        Create.Index("IX_ComparisonProducts_ProductId").OnTable("ComparisonProducts").OnColumn("ProductId");
    }
}
