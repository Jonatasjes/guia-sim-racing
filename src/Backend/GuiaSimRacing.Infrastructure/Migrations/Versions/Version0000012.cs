using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.LISTING_AFFILIATE_URL, "Adding the affiliate link to the listings")]
public class Version0000012 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Listings").AddColumn("AffiliateUrl").AsString(1000).Nullable();
    }
}
