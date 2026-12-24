using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>Site onde os produtos do catálogo são vendidos: loja própria ou marketplace.</summary>
public class Seller : EntityBase
{
    /// <summary>Único, sem diferenciar maiúsculas.</summary>
    public string Name { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }

    /// <summary>Em marketplace, cada preço informa quem vende (<see cref="PriceSnapshot.SoldBy"/>).</summary>
    public SellerType Type { get; set; } = SellerType.Store;

    /// <summary>false: os anúncios da loja saem do melhor preço e da média, sem perder o histórico.</summary>
    public bool IsActive { get; set; } = true;
}
