using ClosedXML.Excel;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;

/// <summary>Lê a planilha do catálogo, aba por aba, no mesmo formato das abas da planilha de cadastro.</summary>
internal static class CatalogSpreadsheetReader
{
    private const int SKU_MAX_LENGTH = 60;
    private const int BRAND_MAX_LENGTH = 60;
    private const int MODEL_MAX_LENGTH = 120;
    private const int SERIES_MAX_LENGTH = 60;
    private const int QUICK_RELEASE_MAX_LENGTH = 100;
    private const int URL_MAX_LENGTH = 500;

    private static readonly string[] ComponentColumns = ["SKU", "Status", "Brand", "Model", "Series", "WeightKg", "Connection", "Notes"];

    // Cockpits, bancos e suportes de monitor não têm conexão elétrica: as abas deles não trazem a coluna Connection.
    private static readonly string[] StructureColumns = ["SKU", "Status", "Brand", "Model", "Series", "WeightKg", "Notes"];

    public static CatalogSpreadsheet Read(Stream file)
    {
        XLWorkbook workbook;

        try
        {
            workbook = new XLWorkbook(file);
        }
        catch (Exception)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.CATALOG_FILE_INVALID]);
        }

        using (workbook)
        {
            var catalog = new CatalogSpreadsheet();

            ReadWheelBases(workbook, catalog);
            ReadSteeringWheels(workbook, catalog);
            ReadPedals(workbook, catalog);
            ReadShifters(workbook, catalog);
            ReadHandbrakes(workbook, catalog);
            ReadAccessories(workbook, catalog);
            ReadCockpits(workbook, catalog);
            ReadSeats(workbook, catalog);
            ReadMonitorStands(workbook, catalog);
            ReadProducts(workbook, catalog);
            ReadProductComponents(workbook, catalog);
            ReadCompatibility(workbook, catalog);

            return catalog;
        }
    }

    private static void ReadWheelBases(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "DriveType", "PeakTorqueNm", "HoldingTorqueNm", "MaxRotationDeg", "QuickReleaseStandard",
            "IntegratedSteeringWheel", "PowerSupplyIncluded", "Cooling", "MountTypes", "HasDisplay"];

        ReadComponents(workbook, catalog, "WheelBases", columns, row =>
        {
            var wheelBase = new WheelBase
            {
                DriveType = row.RequiredEnum<WheelBaseDriveType>("DriveType"),
                PeakTorqueNm = row.RequiredPositiveDecimal("PeakTorqueNm"),
                HoldingTorqueNm = row.OptionalPositiveDecimal("HoldingTorqueNm"),
                MaxRotationDeg = row.OptionalShort("MaxRotationDeg"),
                QuickReleaseStandard = row.OptionalText("QuickReleaseStandard", QUICK_RELEASE_MAX_LENGTH),
                IntegratedSteeringWheel = row.RequiredBool("IntegratedSteeringWheel"),
                PowerSupplyIncluded = row.RequiredBool("PowerSupplyIncluded"),
                Cooling = row.OptionalEnum<CoolingType>("Cooling"),
                MountTypes = row.Flags<MountType>("MountTypes"),
                HasDisplay = row.RequiredBool("HasDisplay")
            };

            if (wheelBase.HoldingTorqueNm > wheelBase.PeakTorqueNm)
                row.AddError(ResourceMessagesException.CATALOG_HOLDING_TORQUE_ABOVE_PEAK);

            return wheelBase;
        });
    }

    private static void ReadSteeringWheels(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "ItemType", "Shape", "GripMaterial", "ButtonCount", "EncoderCount", "MultiPositionSwitchCount",
            "HasFunkySwitch", "HasShiftPaddles", "ShiftPaddleSensor", "HasClutchPaddles", "HasDisplay", "HasRevLights", "QuickReleaseStandard", "DiameterMm"];

        ReadComponents(workbook, catalog, "SteeringWheels", columns, row => new SteeringWheel
        {
            ItemType = row.RequiredEnum<SteeringWheelItemType>("ItemType"),
            Shape = row.OptionalEnum<SteeringWheelShape>("Shape"),
            GripMaterial = row.OptionalEnum<GripMaterial>("GripMaterial"),
            ButtonCount = row.OptionalShort("ButtonCount"),
            EncoderCount = row.OptionalShort("EncoderCount"),
            MultiPositionSwitchCount = row.OptionalShort("MultiPositionSwitchCount"),
            HasFunkySwitch = row.OptionalBool("HasFunkySwitch"),
            HasShiftPaddles = row.RequiredBool("HasShiftPaddles"),
            ShiftPaddleSensor = row.OptionalEnum<PaddleSensor>("ShiftPaddleSensor"),
            HasClutchPaddles = row.OptionalBool("HasClutchPaddles"),
            HasDisplay = row.RequiredBool("HasDisplay"),
            HasRevLights = row.OptionalBool("HasRevLights"),
            QuickReleaseStandard = row.OptionalText("QuickReleaseStandard", QUICK_RELEASE_MAX_LENGTH),
            DiameterMm = row.OptionalShort("DiameterMm")
        });
    }

    private static void ReadPedals(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "Composition", "ThrottleSensor", "BrakeSensor", "ClutchSensor", "BrakeMaxForceKg", "LoadCellCapacityKg",
            "AdjustableTravel", "AdjustableStiffness", "HasVibration", "Invertible", "HasBasePlate"];

        ReadComponents(workbook, catalog, "Pedals", columns, row =>
        {
            var pedal = new Pedal
            {
                Composition = row.RequiredEnum<PedalComposition>("Composition"),
                ThrottleSensor = row.OptionalEnum<PedalSensor>("ThrottleSensor"),
                BrakeSensor = row.OptionalEnum<PedalSensor>("BrakeSensor"),
                ClutchSensor = row.OptionalEnum<PedalSensor>("ClutchSensor"),
                BrakeMaxForceKg = row.OptionalPositiveDecimal("BrakeMaxForceKg"),
                LoadCellCapacityKg = row.OptionalPositiveDecimal("LoadCellCapacityKg"),
                AdjustableTravel = row.OptionalBool("AdjustableTravel"),
                AdjustableStiffness = row.OptionalBool("AdjustableStiffness"),
                HasVibration = row.OptionalBool("HasVibration"),
                Invertible = row.OptionalBool("Invertible"),
                HasBasePlate = row.OptionalBool("HasBasePlate")
            };

            if (pedal.LoadCellCapacityKg is not null && pedal.BrakeSensor != PedalSensor.LoadCell)
                row.AddError(ResourceMessagesException.CATALOG_LOAD_CELL_WITHOUT_SENSOR);

            return pedal;
        });
    }

    private static void ReadShifters(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "ShifterType", "HPatternGears", "SensorType", "Mechanism", "CombinedWithSKU"];

        ReadComponents(workbook, catalog, "Shifters", columns, row => new Shifter
        {
            ShifterType = row.RequiredEnum<ShifterType>("ShifterType"),
            HPatternGears = row.OptionalText("HPatternGears", 10),
            SensorType = row.OptionalEnum<ShifterSensor>("SensorType"),
            Mechanism = row.OptionalEnum<ShifterMechanism>("Mechanism")
        }, combinedWithColumn: "CombinedWithSKU");
    }

    private static void ReadHandbrakes(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "SensorType", "Orientation", "MaxForceKg", "AdjustableTension", "CombinedWithSKU"];

        ReadComponents(workbook, catalog, "Handbrakes", columns, row => new Handbrake
        {
            SensorType = row.OptionalEnum<HandbrakeSensor>("SensorType"),
            Orientation = row.OptionalEnum<HandbrakeOrientation>("Orientation"),
            MaxForceKg = row.OptionalPositiveDecimal("MaxForceKg"),
            AdjustableTension = row.OptionalBool("AdjustableTension")
        }, combinedWithColumn: "CombinedWithSKU");
    }

    private static void ReadAccessories(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. ComponentColumns, "AccessoryType"];

        ReadComponents(workbook, catalog, "Accessories", columns, row => new Accessory
        {
            AccessoryType = row.RequiredEnum<AccessoryType>("AccessoryType")
        });
    }

    private static void ReadCockpits(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. StructureColumns, "CockpitType", "Foldable", "FrameMaterial", "ProfileSize", "MaxTorqueNm", "WheelBaseMounts",
            "SeatIncluded", "SeatType", "IncludesShifterMount", "IncludesMonitorMount", "MaxUserWeightKg", "LengthCm", "WidthCm", "HeightCm"];

        ReadComponents(workbook, catalog, "Cockpits", columns, row => new Cockpit
        {
            CockpitType = row.OptionalEnum<CockpitType>("CockpitType"),
            Foldable = row.OptionalBool("Foldable"),
            FrameMaterial = row.OptionalEnum<FrameMaterial>("FrameMaterial"),
            ProfileSize = row.OptionalText("ProfileSize", 20),
            MaxTorqueNm = row.OptionalPositiveDecimal("MaxTorqueNm"),
            WheelBaseMounts = row.Flags<MountType>("WheelBaseMounts"),
            SeatIncluded = row.OptionalBool("SeatIncluded"),
            SeatType = row.OptionalEnum<SeatType>("SeatType"),
            IncludesShifterMount = row.OptionalBool("IncludesShifterMount"),
            IncludesMonitorMount = row.OptionalBool("IncludesMonitorMount"),
            MaxUserWeightKg = row.OptionalPositiveDecimal("MaxUserWeightKg"),
            LengthCm = row.OptionalPositiveDecimal("LengthCm"),
            WidthCm = row.OptionalPositiveDecimal("WidthCm"),
            HeightCm = row.OptionalPositiveDecimal("HeightCm")
        });
    }

    private static void ReadSeats(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. StructureColumns, "SeatType", "CoverMaterial", "ShellMaterial", "MountTypes", "SlidersIncluded",
            "SeatWidthCm", "MaxUserWeightKg"];

        ReadComponents(workbook, catalog, "Seats", columns, row => new Seat
        {
            SeatType = row.OptionalEnum<SeatType>("SeatType"),
            CoverMaterial = row.OptionalText("CoverMaterial", 60),
            ShellMaterial = row.OptionalText("ShellMaterial", 60),
            MountTypes = row.Flags<MountType>("MountTypes"),
            SlidersIncluded = row.OptionalBool("SlidersIncluded"),
            SeatWidthCm = row.OptionalPositiveDecimal("SeatWidthCm"),
            MaxUserWeightKg = row.OptionalPositiveDecimal("MaxUserWeightKg")
        });
    }

    private static void ReadMonitorStands(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = [.. StructureColumns, "MountStyle", "MonitorCount", "MaxScreenSizeInch", "MaxLoadPerMonitorKg",
            "VesaPatterns", "AdjustableHeight"];

        ReadComponents(workbook, catalog, "MonitorStands", columns, row =>
        {
            var stand = new MonitorStand
            {
                MountStyle = row.OptionalEnum<MonitorMountStyle>("MountStyle"),
                MonitorCount = row.OptionalShort("MonitorCount"),
                MaxScreenSizeInch = row.OptionalPositiveDecimal("MaxScreenSizeInch"),
                MaxLoadPerMonitorKg = row.OptionalPositiveDecimal("MaxLoadPerMonitorKg"),
                VesaPatterns = row.OptionalText("VesaPatterns", 60),
                AdjustableHeight = row.OptionalBool("AdjustableHeight")
            };

            if (stand.MonitorCount == 0)
                row.AddError(ResourceMessagesException.CATALOG_FIELD_MUST_BE_POSITIVE, "MonitorCount");

            return stand;
        });
    }

    /// <summary>Lê as colunas comuns a todos os componentes e delega as específicas para <paramref name="createComponent"/>.</summary>
    private static void ReadComponents(
        XLWorkbook workbook,
        CatalogSpreadsheet catalog,
        string sheetName,
        string[] columns,
        Func<CatalogRow, Component> createComponent,
        string? combinedWithColumn = null)
    {
        var sheet = CatalogSheet.Open(workbook, sheetName, columns, catalog.Errors);

        if (sheet is null)
            return;

        // Coluna opcional, como na aba Products: sem ela, as imagens do banco são mantidas.
        var hasImageColumn = sheet.HasColumn("ImageUrls");

        foreach (var row in sheet.Rows())
        {
            var component = createComponent(row);

            component.Sku = row.RequiredText("SKU", SKU_MAX_LENGTH);
            component.Status = row.OptionalEnum<CatalogStatus>("Status") ?? CatalogStatus.Active;
            component.Brand = row.RequiredText("Brand", BRAND_MAX_LENGTH);
            component.Model = row.RequiredText("Model", MODEL_MAX_LENGTH);
            component.Series = row.OptionalText("Series", SERIES_MAX_LENGTH);
            component.WeightKg = row.OptionalPositiveDecimal("WeightKg");
            component.Connection = sheet.HasColumn("Connection") ? row.Flags<ConnectionType>("Connection") : ConnectionType.None;
            component.Notes = row.OptionalText("Notes");

            if (hasImageColumn)
                component.ImageUrls = row.ImageUrlList("ImageUrls", URL_MAX_LENGTH);

            var combinedWithSku = combinedWithColumn is null ? null : row.OptionalText(combinedWithColumn);

            catalog.Components.Add(new ComponentDraft(sheet.Name, row.Number, component, combinedWithSku, hasImageColumn));
        }
    }

    private static void ReadProducts(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = ["SKU", "Status", "Name", "Brand", "Model", "Series", "ProductType", "Platforms", "Url",
            "WeightKg", "Connection", "Notes", "TargetLevel", "LevelNotes"];

        var sheet = CatalogSheet.Open(workbook, "Products", columns, catalog.Errors);

        if (sheet is null)
            return;

        // Imagens: links separados por ";", o primeiro é a imagem principal. A coluna é opcional:
        // sem ela, as imagens do banco (por exemplo, cadastradas pelo endpoint) são mantidas.
        // "ImageUrl" é o nome antigo da coluna e continua aceito.
        var imageColumn = sheet.HasColumn("ImageUrls") ? "ImageUrls"
            : sheet.HasColumn("ImageUrl") ? "ImageUrl"
            : null;

        foreach (var row in sheet.Rows())
        {
            var product = new Product
            {
                Sku = row.RequiredText("SKU", SKU_MAX_LENGTH),
                Status = row.OptionalEnum<CatalogStatus>("Status") ?? CatalogStatus.Active,
                Name = row.RequiredText("Name", 200),
                Brand = row.RequiredText("Brand", BRAND_MAX_LENGTH),
                Model = row.RequiredText("Model", MODEL_MAX_LENGTH),
                Series = row.OptionalText("Series", SERIES_MAX_LENGTH),
                ProductType = row.RequiredEnum<ProductType>("ProductType"),
                Platforms = row.Flags<Platform>("Platforms"),
                Url = row.OptionalText("Url", URL_MAX_LENGTH),
                ImageUrls = imageColumn is null ? [] : row.ImageUrlList(imageColumn, URL_MAX_LENGTH),
                WeightKg = row.OptionalPositiveDecimal("WeightKg"),
                Connection = row.Flags<ConnectionType>("Connection"),
                Notes = row.OptionalText("Notes"),
                TargetLevel = row.OptionalEnum<TargetLevel>("TargetLevel"),
                LevelNotes = row.OptionalText("LevelNotes", 300)
            };

            catalog.Products.Add(new ProductDraft(row.Number, product, imageColumn is not null));
        }
    }

    private static void ReadProductComponents(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        var sheet = CatalogSheet.Open(workbook, "ProductComponents", ["ProductSKU", "ComponentSKU", "Quantity"], catalog.Errors);

        if (sheet is null)
            return;

        foreach (var row in sheet.Rows())
        {
            var productSku = row.RequiredText("ProductSKU", SKU_MAX_LENGTH);
            var componentSku = row.RequiredText("ComponentSKU", SKU_MAX_LENGTH);
            var quantity = row.OptionalShort("Quantity") ?? 1;

            if (quantity == 0)
                row.AddError(ResourceMessagesException.CATALOG_FIELD_MUST_BE_POSITIVE, "Quantity");

            catalog.ProductComponents.Add(new ProductComponentDraft(row.Number, productSku, componentSku, quantity));
        }
    }

    private static void ReadCompatibility(XLWorkbook workbook, CatalogSpreadsheet catalog)
    {
        string[] columns = ["SourceSKU", "TargetSKU", "CompatibilityType", "ConnectionMode", "RequiredSKU", "Platforms", "Notes", "Source"];

        var sheet = CatalogSheet.Open(workbook, "Compatibility", columns, catalog.Errors);

        if (sheet is null)
            return;

        foreach (var row in sheet.Rows())
        {
            var sourceSku = row.RequiredText("SourceSKU", SKU_MAX_LENGTH);
            var targetSku = row.RequiredText("TargetSKU", SKU_MAX_LENGTH);
            var requiredSku = row.OptionalText("RequiredSKU", SKU_MAX_LENGTH);

            var compatibility = new Compatibility
            {
                CompatibilityType = row.RequiredEnum<CompatibilityType>("CompatibilityType"),
                ConnectionMode = row.RequiredEnum<ConnectionMode>("ConnectionMode"),
                Platforms = row.Flags<Platform>("Platforms"),
                Notes = row.OptionalText("Notes", 1000),
                SourceReference = row.OptionalText("Source", URL_MAX_LENGTH)
            };

            if (sourceSku.Length > 0 && string.Equals(sourceSku, targetSku, StringComparison.OrdinalIgnoreCase))
                row.AddError(ResourceMessagesException.CATALOG_SAME_SOURCE_AND_TARGET);

            catalog.Compatibilities.Add(new CompatibilityDraft(row.Number, sourceSku, targetSku, requiredSku, compatibility));
        }
    }
}
