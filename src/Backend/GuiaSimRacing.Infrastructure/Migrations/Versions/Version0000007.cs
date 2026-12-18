using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.COMPONENT_IMAGE_URLS, "Adding the ImageUrls array to Components")]
public class Version0000007 : ForwardOnlyMigration
{
    public override void Up()
    {
        Execute.Sql("""ALTER TABLE "Components" ADD COLUMN "ImageUrls" text[] NOT NULL DEFAULT '{}';""");
    }
}
