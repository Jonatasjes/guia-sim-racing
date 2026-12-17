using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponsePedalDetailsJson
{
    public PedalComposition Composition { get; set; }
    public PedalSensor? ThrottleSensor { get; set; }
    public PedalSensor? BrakeSensor { get; set; }
    public PedalSensor? ClutchSensor { get; set; }
    public decimal? BrakeMaxForceKg { get; set; }
    public decimal? LoadCellCapacityKg { get; set; }
    public bool? AdjustableTravel { get; set; }
    public bool? AdjustableStiffness { get; set; }
    public bool? HasVibration { get; set; }
    public bool? Invertible { get; set; }
    public bool? HasBasePlate { get; set; }
}
