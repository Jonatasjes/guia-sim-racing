using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class SteeringWheel : Component
{
    public SteeringWheel() : base(ComponentType.SteeringWheel)
    {
    }

    public SteeringWheelItemType ItemType { get; set; }
    public SteeringWheelShape? Shape { get; set; }
    public GripMaterial? GripMaterial { get; set; }
    public short? ButtonCount { get; set; }
    public short? EncoderCount { get; set; }
    public short? MultiPositionSwitchCount { get; set; }
    public bool? HasFunkySwitch { get; set; }
    public bool HasShiftPaddles { get; set; }
    public PaddleSensor? ShiftPaddleSensor { get; set; }
    public bool? HasClutchPaddles { get; set; }
    public bool HasDisplay { get; set; }
    public bool? HasRevLights { get; set; }
    public string? QuickReleaseStandard { get; set; }
    public short? DiameterMm { get; set; }
}
