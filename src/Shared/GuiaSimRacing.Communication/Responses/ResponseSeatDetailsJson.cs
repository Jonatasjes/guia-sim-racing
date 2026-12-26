using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseSeatDetailsJson
{
    public SeatType? SeatType { get; set; }
    public string? CoverMaterial { get; set; }
    public string? ShellMaterial { get; set; }
    public List<MountType> MountTypes { get; set; } = [];
    public bool? SlidersIncluded { get; set; }
    public decimal? SeatWidthCm { get; set; }
    public decimal? MaxUserWeightKg { get; set; }
}
