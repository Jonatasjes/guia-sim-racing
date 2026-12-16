using FluentMigrator;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.CATALOG_SCHEMA, "Replacing the old Products and Categories with the catalog schema")]
public class Version0000004 : ForwardOnlyMigration
{
    public override void Up()
    {
        // O modelo antigo (Products com Tier e Categories) foi substituído pelo catálogo de componentes.
        Execute.Sql(@"
            DROP TABLE IF EXISTS ""ProductCategories"";
            DROP TABLE IF EXISTS ""Categories"";
            DROP TABLE IF EXISTS ""Products"";");

        CreateComponents();
        CreateWheelBases();
        CreateSteeringWheels();
        CreatePedals();
        CreateShifters();
        CreateHandbrakes();
        CreateAccessories();
        CreateProducts();
        CreateProductComponents();
        CreateCompatibility();
    }

    private void CreateComponents()
    {
        Create.Table("Components")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Components").NotNullable()
            .WithColumn("Sku").AsString(60).NotNullable()
            .WithColumn("ComponentType").AsString(20).NotNullable()
            .WithColumn("Brand").AsString(60).NotNullable()
            .WithColumn("Model").AsString(120).NotNullable()
            .WithColumn("Series").AsString(60).Nullable()
            .WithColumn("Status").AsString(20).NotNullable().WithDefaultValue("Active")
            .WithColumn("WeightKg").AsDecimal(6, 2).Nullable()
            .WithColumn("Connection").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("Notes").AsCustom("text").Nullable();

        Create.Index("IX_Components_Sku").OnTable("Components").OnColumn("Sku").Unique();
        Create.Index("IX_Components_Brand_Model").OnTable("Components").OnColumn("Brand").Ascending().OnColumn("Model").Ascending();

        Execute.Sql(@"ALTER TABLE ""Components"" ADD CONSTRAINT ""CK_Components_WeightKg"" CHECK (""WeightKg"" IS NULL OR ""WeightKg"" > 0);");
    }

    private void CreateWheelBases()
    {
        Create.Table("WheelBases")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_WheelBases").NotNullable()
                .ForeignKey("FK_WheelBases_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("DriveType").AsString(15).NotNullable()
            .WithColumn("PeakTorqueNm").AsDecimal(5, 2).NotNullable()
            .WithColumn("HoldingTorqueNm").AsDecimal(5, 2).Nullable()
            .WithColumn("MaxRotationDeg").AsInt16().Nullable()
            .WithColumn("QuickReleaseStandard").AsString(100).Nullable()
            .WithColumn("IntegratedSteeringWheel").AsBoolean().NotNullable()
            .WithColumn("PowerSupplyIncluded").AsBoolean().NotNullable()
            .WithColumn("Cooling").AsString(10).Nullable()
            .WithColumn("MountTypes").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("HasDisplay").AsBoolean().NotNullable();

        Execute.Sql(@"
            ALTER TABLE ""WheelBases"" ADD CONSTRAINT ""CK_WheelBases_PeakTorqueNm"" CHECK (""PeakTorqueNm"" > 0);
            ALTER TABLE ""WheelBases"" ADD CONSTRAINT ""CK_WheelBases_HoldingTorqueNm"" CHECK (""HoldingTorqueNm"" IS NULL OR ""HoldingTorqueNm"" <= ""PeakTorqueNm"");");
    }

    private void CreateSteeringWheels()
    {
        Create.Table("SteeringWheels")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_SteeringWheels").NotNullable()
                .ForeignKey("FK_SteeringWheels_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("ItemType").AsString(15).NotNullable()
            .WithColumn("Shape").AsString(15).Nullable()
            .WithColumn("GripMaterial").AsString(20).Nullable()
            .WithColumn("ButtonCount").AsInt16().Nullable()
            .WithColumn("EncoderCount").AsInt16().Nullable()
            .WithColumn("MultiPositionSwitchCount").AsInt16().Nullable()
            .WithColumn("HasFunkySwitch").AsBoolean().Nullable()
            .WithColumn("HasShiftPaddles").AsBoolean().NotNullable()
            .WithColumn("ShiftPaddleSensor").AsString(15).Nullable()
            .WithColumn("HasClutchPaddles").AsBoolean().Nullable()
            .WithColumn("HasDisplay").AsBoolean().NotNullable()
            .WithColumn("HasRevLights").AsBoolean().Nullable()
            .WithColumn("QuickReleaseStandard").AsString(100).Nullable()
            .WithColumn("DiameterMm").AsInt16().Nullable();

        Execute.Sql(@"
            ALTER TABLE ""SteeringWheels"" ADD CONSTRAINT ""CK_SteeringWheels_Counts""
                CHECK (coalesce(""ButtonCount"", 0) >= 0 AND coalesce(""EncoderCount"", 0) >= 0 AND coalesce(""MultiPositionSwitchCount"", 0) >= 0);");
    }

    private void CreatePedals()
    {
        Create.Table("Pedals")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Pedals").NotNullable()
                .ForeignKey("FK_Pedals_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("Composition").AsString(25).NotNullable()
            .WithColumn("ThrottleSensor").AsString(15).Nullable()
            .WithColumn("BrakeSensor").AsString(15).Nullable()
            .WithColumn("ClutchSensor").AsString(15).Nullable()
            .WithColumn("BrakeMaxForceKg").AsDecimal(5, 1).Nullable()
            .WithColumn("LoadCellCapacityKg").AsDecimal(5, 1).Nullable()
            .WithColumn("AdjustableTravel").AsBoolean().Nullable()
            .WithColumn("AdjustableStiffness").AsBoolean().Nullable()
            .WithColumn("HasVibration").AsBoolean().Nullable()
            .WithColumn("Invertible").AsBoolean().Nullable()
            .WithColumn("HasBasePlate").AsBoolean().Nullable();

        Execute.Sql(@"ALTER TABLE ""Pedals"" ADD CONSTRAINT ""CK_Pedals_LoadCellCapacityKg"" CHECK (""LoadCellCapacityKg"" IS NULL OR ""BrakeSensor"" = 'LoadCell');");
    }

    private void CreateShifters()
    {
        Create.Table("Shifters")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Shifters").NotNullable()
                .ForeignKey("FK_Shifters_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("ShifterType").AsString(25).NotNullable()
            .WithColumn("HPatternGears").AsString(10).Nullable()
            .WithColumn("SensorType").AsString(15).Nullable()
            .WithColumn("Mechanism").AsString(20).Nullable()
            .WithColumn("CombinedWithId").AsGuid().Nullable()
                .ForeignKey("FK_Shifters_Components_CombinedWithId", "Components", "Id").OnDelete(Rule.SetNull);

        Create.Index("IX_Shifters_CombinedWithId").OnTable("Shifters").OnColumn("CombinedWithId");
    }

    private void CreateHandbrakes()
    {
        Create.Table("Handbrakes")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Handbrakes").NotNullable()
                .ForeignKey("FK_Handbrakes_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("SensorType").AsString(15).Nullable()
            .WithColumn("Orientation").AsString(25).Nullable()
            .WithColumn("MaxForceKg").AsDecimal(5, 1).Nullable()
            .WithColumn("AdjustableTension").AsBoolean().Nullable()
            .WithColumn("CombinedWithId").AsGuid().Nullable()
                .ForeignKey("FK_Handbrakes_Components_CombinedWithId", "Components", "Id").OnDelete(Rule.SetNull);

        Create.Index("IX_Handbrakes_CombinedWithId").OnTable("Handbrakes").OnColumn("CombinedWithId");
    }

    private void CreateAccessories()
    {
        Create.Table("Accessories")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Accessories").NotNullable()
                .ForeignKey("FK_Accessories_Components_Id", "Components", "Id").OnDelete(Rule.Cascade)
            .WithColumn("AccessoryType").AsString(20).NotNullable();
    }

    private void CreateProducts()
    {
        Create.Table("Products")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Products").NotNullable()
            .WithColumn("Sku").AsString(60).NotNullable()
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Brand").AsString(60).NotNullable()
            .WithColumn("Model").AsString(120).NotNullable()
            .WithColumn("Series").AsString(60).Nullable()
            .WithColumn("Status").AsString(20).NotNullable().WithDefaultValue("Active")
            .WithColumn("ProductType").AsString(20).NotNullable()
            .WithColumn("Platforms").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("Url").AsString(500).Nullable()
            .WithColumn("ImageUrl").AsString(500).Nullable()
            .WithColumn("WeightKg").AsDecimal(6, 2).Nullable()
            .WithColumn("Connection").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("TargetLevel").AsString(20).Nullable()
            .WithColumn("LevelNotes").AsString(300).Nullable()
            .WithColumn("Notes").AsCustom("text").Nullable();

        Create.Index("IX_Products_Sku").OnTable("Products").OnColumn("Sku").Unique();
        Create.Index("IX_Products_ProductType").OnTable("Products").OnColumn("ProductType");
        Create.Index("IX_Products_Brand").OnTable("Products").OnColumn("Brand");
        Create.Index("IX_Products_TargetLevel").OnTable("Products").OnColumn("TargetLevel");
    }

    private void CreateProductComponents()
    {
        Create.Table("ProductComponents")
            .WithColumn("ProductId").AsGuid().NotNullable().PrimaryKey("PK_ProductComponents")
                .ForeignKey("FK_ProductComponents_Products_ProductId", "Products", "Id").OnDelete(Rule.Cascade)
            .WithColumn("ComponentId").AsGuid().NotNullable().PrimaryKey("PK_ProductComponents")
                .ForeignKey("FK_ProductComponents_Components_ComponentId", "Components", "Id").OnDelete(Rule.None)
            .WithColumn("Quantity").AsInt16().NotNullable().WithDefaultValue(1);

        Create.Index("IX_ProductComponents_ComponentId").OnTable("ProductComponents").OnColumn("ComponentId");

        Execute.Sql(@"ALTER TABLE ""ProductComponents"" ADD CONSTRAINT ""CK_ProductComponents_Quantity"" CHECK (""Quantity"" > 0);");
    }

    private void CreateCompatibility()
    {
        Create.Table("Compatibility")
            .WithColumn("Id").AsGuid().PrimaryKey("PK_Compatibility").NotNullable()
            .WithColumn("SourceId").AsGuid().NotNullable()
                .ForeignKey("FK_Compatibility_Components_SourceId", "Components", "Id").OnDelete(Rule.None)
            .WithColumn("TargetId").AsGuid().NotNullable()
                .ForeignKey("FK_Compatibility_Components_TargetId", "Components", "Id").OnDelete(Rule.None)
            .WithColumn("RequiredId").AsGuid().Nullable()
                .ForeignKey("FK_Compatibility_Components_RequiredId", "Components", "Id").OnDelete(Rule.None)
            .WithColumn("CompatibilityType").AsString(20).NotNullable()
            .WithColumn("ConnectionMode").AsString(10).NotNullable()
            .WithColumn("Platforms").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("Notes").AsString(1000).Nullable()
            .WithColumn("SourceReference").AsString(500).Nullable();

        Create.Index("IX_Compatibility_Source_Target_Type").OnTable("Compatibility")
            .OnColumn("SourceId").Ascending()
            .OnColumn("TargetId").Ascending()
            .OnColumn("CompatibilityType").Ascending()
            .WithOptions().Unique();
        Create.Index("IX_Compatibility_TargetId").OnTable("Compatibility").OnColumn("TargetId");
        Create.Index("IX_Compatibility_RequiredId").OnTable("Compatibility").OnColumn("RequiredId");

        Execute.Sql(@"ALTER TABLE ""Compatibility"" ADD CONSTRAINT ""CK_Compatibility_SourceTarget"" CHECK (""SourceId"" <> ""TargetId"");");
    }
}
