using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

/// <summary>
/// Filtros da listagem de produtos. Campos não enviados (ou listas vazias) não restringem o
/// resultado. Filtros diferentes se somam (E); dentro de uma lista, vale qualquer valor (OU).
/// </summary>
public class RequestFilterProductJson
{
    /// <summary>Texto buscado no nome, na marca, no modelo e no SKU, sem diferenciar maiúsculas.</summary>
    public string? Search { get; set; }

    public List<ProductType>? ProductTypes { get; set; }

    /// <summary>Marcas, sem diferenciar maiúsculas (ex.: "MOZA", "Simagic").</summary>
    public List<string>? Brands { get; set; }

    /// <summary>Produtos que funcionam em pelo menos uma das plataformas.</summary>
    public List<Platform>? Platforms { get; set; }

    public List<TargetLevel>? TargetLevels { get; set; }

    public List<CatalogStatus>? Statuses { get; set; }

    /// <summary>
    /// Só produtos com algum componente compatível com algum componente desse produto
    /// (ex.: o id de uma base, para achar volantes e pedais que funcionam nela).
    /// </summary>
    public Guid? CompatibleWithProductId { get; set; }

    /// <summary>Torque de pico mínimo da base, em Nm. Só traz produtos que têm base.</summary>
    public decimal? MinPeakTorqueNm { get; set; }

    /// <summary>Torque de pico máximo da base, em Nm. Só traz produtos que têm base.</summary>
    public decimal? MaxPeakTorqueNm { get; set; }

    /// <summary>Capacidade mínima da célula de carga do freio, em kg. Só traz produtos com pedal de célula de carga.</summary>
    public decimal? MinLoadCellCapacityKg { get; set; }

    /// <summary>Capacidade máxima da célula de carga do freio, em kg. Só traz produtos com pedal de célula de carga.</summary>
    public decimal? MaxLoadCellCapacityKg { get; set; }

    /// <summary>Preço mínimo, comparado com o melhor preço à vista. Só traz produtos com preço atual.</summary>
    public decimal? MinPrice { get; set; }

    /// <summary>Preço máximo, comparado com o melhor preço à vista. Só traz produtos com preço atual.</summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// true: só produtos com alguma imagem (própria ou de algum componente). false: só os que não
    /// têm nenhuma, nem própria nem nos componentes.
    /// </summary>
    public bool? HasImages { get; set; }

    /// <summary>true: só produtos com review (texto ou vídeo do YouTube). false: só os sem nenhum dos dois.</summary>
    public bool? HasReview { get; set; }

    /// <summary>true: só produtos com nível indicado. false: só os sem nível.</summary>
    public bool? HasTargetLevel { get; set; }

    /// <summary>true: só produtos ativados. false: só os desativados no admin.</summary>
    public bool? IsActive { get; set; }

    /// <summary>Ordem da listagem. Sem esse campo, pelo nome.</summary>
    public ProductSort Sort { get; set; }
}
