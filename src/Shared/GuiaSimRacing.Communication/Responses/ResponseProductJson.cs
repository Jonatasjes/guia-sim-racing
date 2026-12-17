using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseProductJson
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; }
    public ProductType ProductType { get; set; }
    public List<Platform> Platforms { get; set; } = [];
    public string? Url { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? WeightKg { get; set; }
    public List<ConnectionType> Connections { get; set; } = [];
    public TargetLevel? TargetLevel { get; set; }
    public string? LevelNotes { get; set; }
    public string? Notes { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }

    /// <summary>Componentes que vêm no produto. Um produto avulso tem um só; um kit tem vários.</summary>
    public List<ResponseProductComponentJson> Components { get; set; } = [];
}
