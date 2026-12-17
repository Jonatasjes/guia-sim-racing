using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseShifterDetailsJson
{
    public ShifterType ShifterType { get; set; }
    public string? HPatternGears { get; set; }
    public ShifterSensor? SensorType { get; set; }
    public ShifterMechanism? Mechanism { get; set; }

    /// <summary>Freio de mão do mesmo aparelho, quando câmbio e freio de mão são uma peça só.</summary>
    public ResponseComponentReferenceJson? CombinedWith { get; set; }
}
