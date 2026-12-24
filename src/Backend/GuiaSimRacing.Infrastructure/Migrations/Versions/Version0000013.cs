using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.PRODUCT_IS_ACTIVE, "Adding the flag that hides a product from the site")]
public class Version0000013 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Products").AddColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true);
    }
}
