using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>Cockpit completo ou suporte de volante.</summary>
public class Cockpit : Component
{
    public Cockpit() : base(ComponentType.Cockpit)
    {
    }

    public CockpitType? CockpitType { get; set; }
    public bool? Foldable { get; set; }
    public FrameMaterial? FrameMaterial { get; set; }

    /// <summary>Medida do perfil de alumínio (ex.: "40x160"), quando a estrutura é de perfil.</summary>
    public string? ProfileSize { get; set; }

    /// <summary>Torque máximo de base que a estrutura aguenta, segundo o fabricante.</summary>
    public decimal? MaxTorqueNm { get; set; }

    public MountType WheelBaseMounts { get; set; }
    public bool? SeatIncluded { get; set; }
    public SeatType? SeatType { get; set; }
    public bool? IncludesShifterMount { get; set; }
    public bool? IncludesMonitorMount { get; set; }
    public decimal? MaxUserWeightKg { get; set; }
    public decimal? LengthCm { get; set; }
    public decimal? WidthCm { get; set; }
    public decimal? HeightCm { get; set; }
}
