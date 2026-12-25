using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_USERS, "Creating the Users table")]
public class Version0000014 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Users").NotNullable()
            .WithColumn("Email").AsString(254).NotNullable()
            .WithColumn("PasswordHash").AsString(60).NotNullable()
            .WithColumn("MustChangePassword").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("FailedLoginAttempts").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("LockedUntil").AsCustom("timestamp with time zone").Nullable();

        Execute.Sql(@"CREATE UNIQUE INDEX ""IX_Users_Email"" ON ""Users"" (lower(""Email""));");

        // O usuário é inserido à mão: sem isto, dava para gravar a senha em texto por engano.
        Execute.Sql(@"
            ALTER TABLE ""Users"" ADD CONSTRAINT ""CK_Users_PasswordHash""
            CHECK (""PasswordHash"" ~ '^[$]2[aby][$][0-9][0-9][$][./A-Za-z0-9]+$' AND length(""PasswordHash"") = 60);");
    }
}
