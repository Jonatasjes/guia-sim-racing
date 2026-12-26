using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>Suporte de monitor ou TV, preso ao cockpit ou de chão.</summary>
public class MonitorStand : Component
{
    public MonitorStand() : base(ComponentType.MonitorStand)
    {
    }

    public MonitorMountStyle? MountStyle { get; set; }
    public short? MonitorCount { get; set; }
    public decimal? MaxScreenSizeInch { get; set; }
    public decimal? MaxLoadPerMonitorKg { get; set; }

    /// <summary>Padrões VESA aceitos, como a loja informa (ex.: "75 a 300").</summary>
    public string? VesaPatterns { get; set; }

    public bool? AdjustableHeight { get; set; }
}
