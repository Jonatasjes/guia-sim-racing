using FluentMigrator;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.COCKPITS_SEATS_MONITOR_STANDS, "Adding Cockpits, Seats and MonitorStands components")]
public class Version0000017 : ForwardOnlyMigration
{
    public override void Up()
    {
        CreateCockpits();
        CreateSeats();
        CreateMonitorStands();

        // Os novos tipos de compatibilidade e de acessório têm nomes maiores que 20 caracteres
        // (ex.: "AccessoryToMonitorStand").
        Alter.Column("CompatibilityType").OnTable("Compatibility").AsString(30).NotNullable();
        Alter.Column("AccessoryType").OnTable("Accessories").AsString(30).NotNullable();

        // A mesma peça pode encaixar no mesmo destino direto e também por um adaptador (RequiredId),
        // ou por adaptadores diferentes. O item exigido passa a fazer parte da chave; sem adaptador,
        // continua valendo uma ligação só por origem, destino e tipo.
        Delete.Index("IX_Compatibility_Source_Target_Type").OnTable("Compatibility");
        Execute.Sql(@"
            CREATE UNIQUE INDEX ""IX_Compatibility_Source_Target_Type_Required"" ON ""Compatibility""
                (""SourceId"", ""TargetId"", ""CompatibilityType"", COALESCE(""RequiredId"", '00000000-0000-0000-0000-000000000000'::uuid));");
    }

    private void CreateCockpits()
    {
        Create.Table("Cockpits")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Cockpits").NotNullable()
                .ForeignKey("FK_Cockpits_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("CockpitType").AsString(20).Nullable()
            .WithColumn("Foldable").AsBoolean().Nullable()
            .WithColumn("FrameMaterial").AsString(15).Nullable()
            .WithColumn("ProfileSize").AsString(20).Nullable()
            .WithColumn("MaxTorqueNm").AsDecimal(5, 2).Nullable()
            .WithColumn("WheelBaseMounts").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("SeatIncluded").AsBoolean().Nullable()
            .WithColumn("SeatType").AsString(15).Nullable()
            .WithColumn("IncludesShifterMount").AsBoolean().Nullable()
            .WithColumn("IncludesMonitorMount").AsBoolean().Nullable()
            .WithColumn("MaxUserWeightKg").AsDecimal(5, 1).Nullable()
            .WithColumn("LengthCm").AsDecimal(6, 1).Nullable()
            .WithColumn("WidthCm").AsDecimal(6, 1).Nullable()
            .WithColumn("HeightCm").AsDecimal(6, 1).Nullable();

        Execute.Sql(@"ALTER TABLE ""Cockpits"" ADD CONSTRAINT ""CK_Cockpits_MaxTorqueNm"" CHECK (""MaxTorqueNm"" IS NULL OR ""MaxTorqueNm"" > 0);");
    }

    private void CreateSeats()
    {
        Create.Table("Seats")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Seats").NotNullable()
                .ForeignKey("FK_Seats_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("SeatType").AsString(15).Nullable()
            .WithColumn("CoverMaterial").AsString(60).Nullable()
            .WithColumn("ShellMaterial").AsString(60).Nullable()
            .WithColumn("MountTypes").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("SlidersIncluded").AsBoolean().Nullable()
            .WithColumn("SeatWidthCm").AsDecimal(5, 1).Nullable()
            .WithColumn("MaxUserWeightKg").AsDecimal(5, 1).Nullable();
    }

    private void CreateMonitorStands()
    {
        Create.Table("MonitorStands")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_MonitorStands").NotNullable()
                .ForeignKey("FK_MonitorStands_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("MountStyle").AsString(15).Nullable()
            .WithColumn("MonitorCount").AsInt16().Nullable()
            .WithColumn("MaxScreenSizeInch").AsDecimal(4, 1).Nullable()
            .WithColumn("MaxLoadPerMonitorKg").AsDecimal(5, 1).Nullable()
            .WithColumn("VesaPatterns").AsString(60).Nullable()
            .WithColumn("AdjustableHeight").AsBoolean().Nullable();

        Execute.Sql(@"ALTER TABLE ""MonitorStands"" ADD CONSTRAINT ""CK_MonitorStands_MonitorCount"" CHECK (""MonitorCount"" IS NULL OR ""MonitorCount"" > 0);");
    }
}
