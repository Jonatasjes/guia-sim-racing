using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.SETUP_OPTIONAL_PRODUCTS, "Adding optional products to the setups")]
public class Version0000019 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("SetupProducts")
            .AddColumn("IsOptional").AsBoolean().NotNullable().WithDefaultValue(false)
            .AddColumn("Note").AsString(200).Nullable();
    }
}
