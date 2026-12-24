using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

/// <summary>Filtros da listagem de componentes (vão na query string). Campos não enviados não restringem.</summary>
public class RequestFilterComponentsJson
{
    /// <summary>Trecho do SKU, da marca, do modelo ou da série.</summary>
    public string? Search { get; set; }

    /// <summary>Só componentes desse tipo.</summary>
    public ComponentType? ComponentType { get; set; }

    /// <summary>true: só peças com imagem. false: só as sem nenhuma imagem.</summary>
    public bool? HasImages { get; set; }

    /// <summary>
    /// true: só peças que aparecem em produtos, mas apenas em kits (não são vendidas sozinhas).
    /// false: só peças vendidas sozinhas em algum produto avulso.
    /// </summary>
    public bool? OnlyInKits { get; set; }
}
