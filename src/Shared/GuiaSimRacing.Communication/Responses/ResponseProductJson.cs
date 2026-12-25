using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseProductJson
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    /// <summary>Endereço do produto no site (ex.: base-moza-r5).</summary>
    public string Slug { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; }

    /// <summary>false: desativado no admin, não aparece no site.</summary>
    public bool IsActive { get; set; }
    public ProductType ProductType { get; set; }
    public List<Platform> Platforms { get; set; } = [];
    public string? Url { get; set; }

    /// <summary>Imagem principal (a primeira de <see cref="ImageUrls"/>). Null se não houver nenhuma imagem.</summary>
    public string? MainImageUrl { get; set; }

    /// <summary>
    /// Imagens para a galeria, na ordem de exibição: as próprias do produto; se ele não tiver,
    /// as do componente (produto avulso) ou a principal de cada componente (kit).
    /// </summary>
    public List<string> ImageUrls { get; set; } = [];

    public decimal? WeightKg { get; set; }
    public List<ConnectionType> Connections { get; set; } = [];
    public TargetLevel? TargetLevel { get; set; }
    public string? LevelNotes { get; set; }
    public string? Notes { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }

    /// <summary>Componentes que vêm no produto. Um produto avulso tem um só; um kit tem vários.</summary>
    public List<ResponseProductComponentJson> Components { get; set; } = [];

    /// <summary>
    /// Produtos que vêm com alguma peça citada nas compatibilidades. O motivo está na compatibilidade da
    /// peça, em components.
    /// </summary>
    public List<ResponseCompatibleProductJson> CompatibleProducts { get; set; } = [];
}
