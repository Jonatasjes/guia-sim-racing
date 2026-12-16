using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.ADD_PRODUCT_REVIEW, "Adding review content and YouTube URL to Products")]
public class Version0000005 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Products")
            .AddColumn("ReviewContent").AsCustom("text").Nullable()
            .AddColumn("YoutubeUrl").AsString(500).Nullable();
    }
}
