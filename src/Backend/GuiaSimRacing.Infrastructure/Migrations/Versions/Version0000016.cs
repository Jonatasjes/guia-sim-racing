using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.COMPARISON_YOUTUBE_URL, "Adding the YouTube URL to Comparisons")]
public class Version0000016 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Comparisons")
            .AddColumn("YoutubeUrl").AsString(500).Nullable();
    }
}
