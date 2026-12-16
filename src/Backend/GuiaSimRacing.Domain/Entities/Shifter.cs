using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Shifter : Component
{
    public Shifter() : base(ComponentType.Shifter)
    {
    }

    public ShifterType ShifterType { get; set; }
    public string? HPatternGears { get; set; }
    public ShifterSensor? SensorType { get; set; }
    public ShifterMechanism? Mechanism { get; set; }

    /// <summary>Freio de mão do mesmo aparelho, quando câmbio e freio de mão são uma peça só.</summary>
    public Guid? CombinedWithId { get; set; }
    public Component? CombinedWith { get; set; }
}
