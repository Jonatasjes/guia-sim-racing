using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.ADD_PRODUCT_IMAGE_URL, "Adding ImageUrl to Products")]
public class Version0000003 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Products")
            .AddColumn("ImageUrl").AsCustom("text").Nullable();
    }
}
