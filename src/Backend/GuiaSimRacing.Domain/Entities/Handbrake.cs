using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Handbrake : Component
{
    public Handbrake() : base(ComponentType.Handbrake)
    {
    }

    public HandbrakeSensor? SensorType { get; set; }
    public HandbrakeOrientation? Orientation { get; set; }
    public decimal? MaxForceKg { get; set; }
    public bool? AdjustableTension { get; set; }

    /// <summary>Câmbio do mesmo aparelho, quando câmbio e freio de mão são uma peça só.</summary>
    public Guid? CombinedWithId { get; set; }
    public Component? CombinedWith { get; set; }
}
