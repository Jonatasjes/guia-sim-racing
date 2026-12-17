using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseHandbrakeDetailsJson
{
    public HandbrakeSensor? SensorType { get; set; }
    public HandbrakeOrientation? Orientation { get; set; }
    public decimal? MaxForceKg { get; set; }
    public bool? AdjustableTension { get; set; }

    /// <summary>Câmbio do mesmo aparelho, quando câmbio e freio de mão são uma peça só.</summary>
    public ResponseComponentReferenceJson? CombinedWith { get; set; }
}
