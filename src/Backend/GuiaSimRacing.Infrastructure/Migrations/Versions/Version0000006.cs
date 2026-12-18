using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.PRODUCT_IMAGE_URLS, "Replacing ImageUrl with the ImageUrls array in Products")]
public class Version0000006 : ForwardOnlyMigration
{
    public override void Up()
    {
        Execute.Sql("""ALTER TABLE "Products" ADD COLUMN "ImageUrls" text[] NOT NULL DEFAULT '{}';""");

        // A imagem que já existia vira a primeira (principal) da lista.
        Execute.Sql("""UPDATE "Products" SET "ImageUrls" = ARRAY["ImageUrl"] WHERE "ImageUrl" IS NOT NULL AND "ImageUrl" <> '';""");

        Delete.Column("ImageUrl").FromTable("Products");
    }
}
