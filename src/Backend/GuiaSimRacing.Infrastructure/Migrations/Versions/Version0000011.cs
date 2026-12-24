using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.SELLER_TYPE_AND_SOLD_BY, "Adding the seller type (store or marketplace) and who sold each price")]
public class Version0000011 : ForwardOnlyMigration
{
    public override void Up()
    {
        // As lojas já cadastradas viram loja própria; os marketplaces são marcados no admin.
        Alter.Table("Sellers").AddColumn("Type").AsString(20).NotNullable().WithDefaultValue("Store");

        Alter.Table("PriceSnapshots").AddColumn("SoldBy").AsString(100).Nullable();
    }
}
