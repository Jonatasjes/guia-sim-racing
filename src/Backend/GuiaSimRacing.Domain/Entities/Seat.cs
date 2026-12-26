using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>Banco vendido separado do cockpit.</summary>
public class Seat : Component
{
    public Seat() : base(ComponentType.Seat)
    {
    }

    public SeatType? SeatType { get; set; }
    public string? CoverMaterial { get; set; }
    public string? ShellMaterial { get; set; }
    public MountType MountTypes { get; set; }
    public bool? SlidersIncluded { get; set; }
    public decimal? SeatWidthCm { get; set; }
    public decimal? MaxUserWeightKg { get; set; }
}
