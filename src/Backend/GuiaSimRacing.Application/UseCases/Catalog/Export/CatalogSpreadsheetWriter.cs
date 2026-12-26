using ClosedXML.Excel;
using GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;
using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Application.UseCases.Catalog.Export;

/// <summary>
/// Monta a planilha do catálogo no mesmo formato que a importação lê: mesmas abas, mesmos
/// cabeçalhos e valores em português. Exportar e importar de volta sem mudar nada deixa o
/// catálogo igual.
/// </summary>
internal static class CatalogSpreadsheetWriter
{
    private const double MAX_COLUMN_WIDTH = 60;

    private static readonly string[] ComponentColumns = ["SKU", "Status", "Brand", "Model", "Series", "WeightKg", "Connection", "Notes", "ImageUrls"];

    // Cockpits, bancos e suportes de monitor: sem a coluna Connection, como na planilha de cadastro.
    private static readonly string[] StructureColumns = ["SKU", "Status", "Brand", "Model", "Series", "WeightKg", "Notes", "ImageUrls"];

    public static byte[] Write(List<Component> components, List<Product> products, List<Compatibility> compatibilities)
    {
        using var workbook = new XLWorkbook();

        WriteComponents(workbook, "WheelBases", components.OfType<WheelBase>(),
            ["DriveType", "PeakTorqueNm", "HoldingTorqueNm", "MaxRotationDeg", "QuickReleaseStandard",
                "IntegratedSteeringWheel", "PowerSupplyIncluded", "Cooling", "MountTypes", "HasDisplay"],
            wheelBase =>
            [
                CatalogValueParser.ToText(wheelBase.DriveType), wheelBase.PeakTorqueNm, wheelBase.HoldingTorqueNm, wheelBase.MaxRotationDeg,
                wheelBase.QuickReleaseStandard, YesNo(wheelBase.IntegratedSteeringWheel), YesNo(wheelBase.PowerSupplyIncluded),
                Text(wheelBase.Cooling), CatalogValueParser.FlagsToText(wheelBase.MountTypes), YesNo(wheelBase.HasDisplay)
            ]);

        WriteComponents(workbook, "SteeringWheels", components.OfType<SteeringWheel>(),
            ["ItemType", "Shape", "GripMaterial", "ButtonCount", "EncoderCount", "MultiPositionSwitchCount", "HasFunkySwitch",
                "HasShiftPaddles", "ShiftPaddleSensor", "HasClutchPaddles", "HasDisplay", "HasRevLights", "QuickReleaseStandard", "DiameterMm"],
            wheel =>
            [
                CatalogValueParser.ToText(wheel.ItemType), Text(wheel.Shape), Text(wheel.GripMaterial), wheel.ButtonCount, wheel.EncoderCount,
                wheel.MultiPositionSwitchCount, YesNo(wheel.HasFunkySwitch), YesNo(wheel.HasShiftPaddles), Text(wheel.ShiftPaddleSensor),
                YesNo(wheel.HasClutchPaddles), YesNo(wheel.HasDisplay), YesNo(wheel.HasRevLights), wheel.QuickReleaseStandard, wheel.DiameterMm
            ]);

        WriteComponents(workbook, "Pedals", components.OfType<Pedal>(),
            ["Composition", "ThrottleSensor", "BrakeSensor", "ClutchSensor", "BrakeMaxForceKg", "LoadCellCapacityKg",
                "AdjustableTravel", "AdjustableStiffness", "HasVibration", "Invertible", "HasBasePlate"],
            pedal =>
            [
                CatalogValueParser.ToText(pedal.Composition), Text(pedal.ThrottleSensor), Text(pedal.BrakeSensor), Text(pedal.ClutchSensor),
                pedal.BrakeMaxForceKg, pedal.LoadCellCapacityKg, YesNo(pedal.AdjustableTravel), YesNo(pedal.AdjustableStiffness),
                YesNo(pedal.HasVibration), YesNo(pedal.Invertible), YesNo(pedal.HasBasePlate)
            ]);

        WriteComponents(workbook, "Shifters", components.OfType<Shifter>(),
            ["ShifterType", "HPatternGears", "SensorType", "Mechanism", "CombinedWithSKU"],
            shifter =>
            [
                CatalogValueParser.ToText(shifter.ShifterType), shifter.HPatternGears, Text(shifter.SensorType), Text(shifter.Mechanism),
                shifter.CombinedWith?.Sku
            ]);

        WriteComponents(workbook, "Handbrakes", components.OfType<Handbrake>(),
            ["SensorType", "Orientation", "MaxForceKg", "AdjustableTension", "CombinedWithSKU"],
            handbrake =>
            [
                Text(handbrake.SensorType), Text(handbrake.Orientation), handbrake.MaxForceKg, YesNo(handbrake.AdjustableTension),
                handbrake.CombinedWith?.Sku
            ]);

        WriteComponents(workbook, "Accessories", components.OfType<Accessory>(),
            ["AccessoryType"],
            accessory => [CatalogValueParser.ToText(accessory.AccessoryType)]);

        WriteStructures(workbook, "Cockpits", components.OfType<Cockpit>(),
            ["CockpitType", "Foldable", "FrameMaterial", "ProfileSize", "MaxTorqueNm", "WheelBaseMounts", "SeatIncluded", "SeatType",
                "IncludesShifterMount", "IncludesMonitorMount", "MaxUserWeightKg", "LengthCm", "WidthCm", "HeightCm"],
            cockpit =>
            [
                Text(cockpit.CockpitType), YesNo(cockpit.Foldable), Text(cockpit.FrameMaterial), cockpit.ProfileSize, cockpit.MaxTorqueNm,
                CatalogValueParser.FlagsToText(cockpit.WheelBaseMounts), YesNo(cockpit.SeatIncluded), Text(cockpit.SeatType),
                YesNo(cockpit.IncludesShifterMount), YesNo(cockpit.IncludesMonitorMount), cockpit.MaxUserWeightKg,
                cockpit.LengthCm, cockpit.WidthCm, cockpit.HeightCm
            ]);

        WriteStructures(workbook, "Seats", components.OfType<Seat>(),
            ["SeatType", "CoverMaterial", "ShellMaterial", "MountTypes", "SlidersIncluded", "SeatWidthCm", "MaxUserWeightKg"],
            seat =>
            [
                Text(seat.SeatType), seat.CoverMaterial, seat.ShellMaterial, CatalogValueParser.FlagsToText(seat.MountTypes),
                YesNo(seat.SlidersIncluded), seat.SeatWidthCm, seat.MaxUserWeightKg
            ]);

        WriteStructures(workbook, "MonitorStands", components.OfType<MonitorStand>(),
            ["MountStyle", "MonitorCount", "MaxScreenSizeInch", "MaxLoadPerMonitorKg", "VesaPatterns", "AdjustableHeight"],
            stand =>
            [
                Text(stand.MountStyle), stand.MonitorCount, stand.MaxScreenSizeInch, stand.MaxLoadPerMonitorKg, stand.VesaPatterns,
                YesNo(stand.AdjustableHeight)
            ]);

        WriteSheet(workbook, "Products",
            ["SKU", "Status", "Name", "Brand", "Model", "Series", "ProductType", "Platforms", "Url", "ImageUrls", "WeightKg",
                "Connection", "Notes", "TargetLevel", "LevelNotes"],
            products.Select(product => new object?[]
            {
                product.Sku, CatalogValueParser.ToText(product.Status), product.Name, product.Brand, product.Model, product.Series,
                CatalogValueParser.ToText(product.ProductType), CatalogValueParser.FlagsToText(product.Platforms), product.Url,
                Images(product.ImageUrls), product.WeightKg, CatalogValueParser.FlagsToText(product.Connection), product.Notes,
                Text(product.TargetLevel), product.LevelNotes
            }));

        WriteSheet(workbook, "ProductComponents",
            ["ProductSKU", "ComponentSKU", "Quantity"],
            products.SelectMany(product => product.Components
                .OrderBy(productComponent => productComponent.Component.ComponentType)
                .ThenBy(productComponent => productComponent.Component.Sku)
                .Select(productComponent => new object?[] { product.Sku, productComponent.Component.Sku, productComponent.Quantity })));

        WriteSheet(workbook, "Compatibility",
            ["SourceSKU", "TargetSKU", "CompatibilityType", "ConnectionMode", "RequiredSKU", "Platforms", "Notes", "Source"],
            compatibilities
                .OrderBy(compatibility => compatibility.CompatibilityType)
                .ThenBy(compatibility => compatibility.Source.Sku)
                .ThenBy(compatibility => compatibility.Target.Sku)
                .Select(compatibility => new object?[]
                {
                    compatibility.Source.Sku, compatibility.Target.Sku, CatalogValueParser.ToText(compatibility.CompatibilityType),
                    CatalogValueParser.ToText(compatibility.ConnectionMode), compatibility.Required?.Sku,
                    CatalogValueParser.FlagsToText(compatibility.Platforms), compatibility.Notes, compatibility.SourceReference
                }));

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    /// <summary>Uma aba de componentes: as colunas comuns e depois as do tipo.</summary>
    private static void WriteComponents<T>(
        XLWorkbook workbook, string sheetName, IEnumerable<T> components, string[] typeColumns, Func<T, object?[]> typeValues)
        where T : Component
    {
        WriteSheet(workbook, sheetName, [.. ComponentColumns, .. typeColumns], components.Select(component => new object?[]
        {
            component.Sku, CatalogValueParser.ToText(component.Status), component.Brand, component.Model, component.Series,
            component.WeightKg, CatalogValueParser.FlagsToText(component.Connection), component.Notes, Images(component.ImageUrls)
        }.Concat(typeValues(component)).ToArray()));
    }

    /// <summary>Aba de cockpits, bancos ou suportes de monitor: as colunas comuns (sem Connection) e depois as do tipo.</summary>
    private static void WriteStructures<T>(
        XLWorkbook workbook, string sheetName, IEnumerable<T> components, string[] typeColumns, Func<T, object?[]> typeValues)
        where T : Component
    {
        WriteSheet(workbook, sheetName, [.. StructureColumns, .. typeColumns], components.Select(component => new object?[]
        {
            component.Sku, CatalogValueParser.ToText(component.Status), component.Brand, component.Model, component.Series,
            component.WeightKg, component.Notes, Images(component.ImageUrls)
        }.Concat(typeValues(component)).ToArray()));
    }

    private static void WriteSheet(XLWorkbook workbook, string name, string[] columns, IEnumerable<object?[]> rows)
    {
        var sheet = workbook.Worksheets.Add(name);

        for (var column = 0; column < columns.Length; column++)
            sheet.Cell(1, column + 1).Value = columns[column];

        var rowNumber = 2;

        foreach (var values in rows)
        {
            for (var column = 0; column < values.Length; column++)
                SetValue(sheet.Cell(rowNumber, column + 1), values[column]);

            rowNumber++;
        }

        var header = sheet.Range(1, 1, 1, columns.Length);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4F4F5");
        sheet.SheetView.FreezeRows(1);
        sheet.Range(1, 1, Math.Max(rowNumber - 1, 1), columns.Length).SetAutoFilter();

        sheet.Columns(1, columns.Length).AdjustToContents();

        foreach (var column in sheet.Columns(1, columns.Length))
        {
            if (column.Width > MAX_COLUMN_WIDTH)
                column.Width = MAX_COLUMN_WIDTH;
        }
    }

    private static void SetValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                return;
            case string text:
                // Texto sempre como texto: "1/2" ou "=algo" não viram data nem fórmula.
                if (text.Length > 0)
                    cell.SetValue(text);
                return;
            case decimal number:
                cell.SetValue((double)number);
                return;
            case short number:
                cell.SetValue((double)number);
                return;
            default:
                cell.SetValue(value.ToString());
                return;
        }
    }

    private static string? Text<TEnum>(TEnum? value) where TEnum : struct, Enum =>
        value is { } enumValue ? CatalogValueParser.ToText(enumValue) : null;

    private static string? YesNo(bool? value) => value switch
    {
        true => "Sim",
        false => "Não",
        null => null
    };

    /// <summary>Imagens separadas por ";", a primeira é a principal (formato da coluna ImageUrls).</summary>
    private static string? Images(List<string> imageUrls) => imageUrls.Count == 0 ? null : string.Join(";", imageUrls);
}
