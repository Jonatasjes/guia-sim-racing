using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseWheelBaseDetailsJson
{
    public WheelBaseDriveType DriveType { get; set; }
    public decimal PeakTorqueNm { get; set; }
    public decimal? HoldingTorqueNm { get; set; }
    public short? MaxRotationDeg { get; set; }
    public string? QuickReleaseStandard { get; set; }
    public bool IntegratedSteeringWheel { get; set; }
    public bool PowerSupplyIncluded { get; set; }
    public CoolingType? Cooling { get; set; }
    public List<MountType> MountTypes { get; set; } = [];
    public bool HasDisplay { get; set; }
}
