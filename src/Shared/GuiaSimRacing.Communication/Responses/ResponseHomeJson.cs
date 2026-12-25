using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Tudo o que a página inicial do site mostra. Uma lista vazia quer dizer que a seção não tem conteúdo.</summary>
public class ResponseHomeJson
{
    /// <summary>Tipos com algum produto, para os atalhos de categoria.</summary>
    public List<ResponseProductTypeCountJson> ProductTypes { get; set; } = [];

    /// <summary>Níveis com algum produto, do iniciante ao profissional.</summary>
    public List<ResponseTargetLevelCountJson> TargetLevels { get; set; } = [];

    /// <summary>Produtos com preço válido, do preço visto mais recentemente para o mais antigo.</summary>
    public List<ResponseProductCardJson> Offers { get; set; } = [];

    /// <summary>Comparações publicadas, da alterada mais recentemente para a mais antiga.</summary>
    public List<ResponseComparisonSummaryJson> Comparisons { get; set; } = [];

    /// <summary>Do review mais novo para o mais antigo.</summary>
    public List<ResponseProductReviewJson> Reviews { get; set; } = [];
}

public class ResponseTargetLevelCountJson
{
    public TargetLevel TargetLevel { get; set; }
    public int Count { get; set; }
}
