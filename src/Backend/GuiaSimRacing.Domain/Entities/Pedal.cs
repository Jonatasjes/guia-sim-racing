using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Pedal : Component
{
    public Pedal() : base(ComponentType.Pedal)
    {
    }

    public PedalComposition Composition { get; set; }
    public PedalSensor? ThrottleSensor { get; set; }
    public PedalSensor? BrakeSensor { get; set; }
    public PedalSensor? ClutchSensor { get; set; }

    /// <summary>Força máxima real na sapata do freio. Quando o fabricante só informa a célula de carga, repete a capacidade dela.</summary>
    public decimal? BrakeMaxForceKg { get; set; }

    /// <summary>Capacidade nominal da célula de carga do freio. Vazio se o freio não tem célula.</summary>
    public decimal? LoadCellCapacityKg { get; set; }

    public bool? AdjustableTravel { get; set; }
    public bool? AdjustableStiffness { get; set; }
    public bool? HasVibration { get; set; }
    public bool? Invertible { get; set; }
    public bool? HasBasePlate { get; set; }
}
