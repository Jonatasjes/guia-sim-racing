namespace GuiaSimRacing.Domain.Entities;

/// <summary>Loja que vende os produtos do catálogo.</summary>
public class Seller : EntityBase
{
    /// <summary>Único, sem diferenciar maiúsculas.</summary>
    public string Name { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }

    /// <summary>false: os anúncios da loja saem do melhor preço e da média, sem perder o histórico.</summary>
    public bool IsActive { get; set; } = true;
}
