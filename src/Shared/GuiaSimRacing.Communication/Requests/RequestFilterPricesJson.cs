using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

/// <summary>Filtros da visão geral de preços. Os não enviados não restringem o resultado.</summary>
public class RequestFilterPricesJson
{
    /// <summary>Texto buscado no nome, na marca, no modelo e no SKU, sem diferenciar maiúsculas.</summary>
    public string? Search { get; set; }

    public ProductType? ProductType { get; set; }

    /// <summary>Só produtos com anúncio ativo nessa loja.</summary>
    public Guid? SellerId { get; set; }

    /// <summary>true: só produtos com melhor preço. false: só os sem, por não ter anúncio ou por nenhum servir no momento.</summary>
    public bool? HasPrice { get; set; }

    /// <summary>true: só produtos com algum anúncio desatualizado. false: só os sem nenhum.</summary>
    public bool? HasOutdated { get; set; }

    /// <summary>true: só produtos com algum preço suspeito, ainda não conferido. false: só os sem nenhum.</summary>
    public bool? HasSuspicious { get; set; }

    /// <summary>true: só produtos ativados. false: só os desativados no admin.</summary>
    public bool? IsActive { get; set; }
}
