using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_CATALOG_IMPORTS, "Creating the CatalogImports table to record each successful import")]
public class Version0000008 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("CatalogImports")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_CatalogImports").NotNullable()
            .WithColumn("ImportedAt").AsCustom("timestamp with time zone").NotNullable();

        Create.Index("IX_CatalogImports_ImportedAt").OnTable("CatalogImports").OnColumn("ImportedAt").Descending();
    }
}
