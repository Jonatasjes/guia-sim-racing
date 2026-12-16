using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import;

internal static class ComponentExtensions
{
    /// <summary>Copia os valores lidos da planilha para um componente que já existe no banco (mesmo tipo).</summary>
    public static void CopyFrom(this Component target, Component source)
    {
        target.Sku = source.Sku;
        target.Brand = source.Brand;
        target.Model = source.Model;
        target.Series = source.Series;
        target.Status = source.Status;
        target.WeightKg = source.WeightKg;
        target.Connection = source.Connection;
        target.Notes = source.Notes;

        switch (target, source)
        {
            case (WheelBase dst, WheelBase src):
                dst.DriveType = src.DriveType;
                dst.PeakTorqueNm = src.PeakTorqueNm;
                dst.HoldingTorqueNm = src.HoldingTorqueNm;
                dst.MaxRotationDeg = src.MaxRotationDeg;
                dst.QuickReleaseStandard = src.QuickReleaseStandard;
                dst.IntegratedSteeringWheel = src.IntegratedSteeringWheel;
                dst.PowerSupplyIncluded = src.PowerSupplyIncluded;
                dst.Cooling = src.Cooling;
                dst.MountTypes = src.MountTypes;
                dst.HasDisplay = src.HasDisplay;
                break;

            case (SteeringWheel dst, SteeringWheel src):
                dst.ItemType = src.ItemType;
                dst.Shape = src.Shape;
                dst.GripMaterial = src.GripMaterial;
                dst.ButtonCount = src.ButtonCount;
                dst.EncoderCount = src.EncoderCount;
                dst.MultiPositionSwitchCount = src.MultiPositionSwitchCount;
                dst.HasFunkySwitch = src.HasFunkySwitch;
                dst.HasShiftPaddles = src.HasShiftPaddles;
                dst.ShiftPaddleSensor = src.ShiftPaddleSensor;
                dst.HasClutchPaddles = src.HasClutchPaddles;
                dst.HasDisplay = src.HasDisplay;
                dst.HasRevLights = src.HasRevLights;
                dst.QuickReleaseStandard = src.QuickReleaseStandard;
                dst.DiameterMm = src.DiameterMm;
                break;

            case (Pedal dst, Pedal src):
                dst.Composition = src.Composition;
                dst.ThrottleSensor = src.ThrottleSensor;
                dst.BrakeSensor = src.BrakeSensor;
                dst.ClutchSensor = src.ClutchSensor;
                dst.BrakeMaxForceKg = src.BrakeMaxForceKg;
                dst.LoadCellCapacityKg = src.LoadCellCapacityKg;
                dst.AdjustableTravel = src.AdjustableTravel;
                dst.AdjustableStiffness = src.AdjustableStiffness;
                dst.HasVibration = src.HasVibration;
                dst.Invertible = src.Invertible;
                dst.HasBasePlate = src.HasBasePlate;
                break;

            case (Shifter dst, Shifter src):
                dst.ShifterType = src.ShifterType;
                dst.HPatternGears = src.HPatternGears;
                dst.SensorType = src.SensorType;
                dst.Mechanism = src.Mechanism;
                break;

            case (Handbrake dst, Handbrake src):
                dst.SensorType = src.SensorType;
                dst.Orientation = src.Orientation;
                dst.MaxForceKg = src.MaxForceKg;
                dst.AdjustableTension = src.AdjustableTension;
                break;

            case (Accessory dst, Accessory src):
                dst.AccessoryType = src.AccessoryType;
                break;
        }
    }

    public static void SetCombinedWith(this Component component, Guid? combinedWithId)
    {
        switch (component)
        {
            case Shifter shifter:
                shifter.CombinedWithId = combinedWithId;
                break;
            case Handbrake handbrake:
                handbrake.CombinedWithId = combinedWithId;
                break;
        }
    }
}
