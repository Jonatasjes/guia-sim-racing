using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class WheelBase : Component
{
    public WheelBase() : base(ComponentType.WheelBase)
    {
    }

    public WheelBaseDriveType DriveType { get; set; }
    public decimal PeakTorqueNm { get; set; }
    public decimal? HoldingTorqueNm { get; set; }
    public short? MaxRotationDeg { get; set; }
    public string? QuickReleaseStandard { get; set; }
    public bool IntegratedSteeringWheel { get; set; }
    public bool PowerSupplyIncluded { get; set; }
    public CoolingType? Cooling { get; set; }
    public MountType MountTypes { get; set; }
    public bool HasDisplay { get; set; }
}
