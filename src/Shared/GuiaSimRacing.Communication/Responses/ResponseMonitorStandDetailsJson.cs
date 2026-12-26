using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseMonitorStandDetailsJson
{
    public MonitorMountStyle? MountStyle { get; set; }
    public short? MonitorCount { get; set; }
    public decimal? MaxScreenSizeInch { get; set; }
    public decimal? MaxLoadPerMonitorKg { get; set; }

    /// <summary>Padrões VESA aceitos, como a loja informa (ex.: "75 a 300").</summary>
    public string? VesaPatterns { get; set; }

    public bool? AdjustableHeight { get; set; }
}
