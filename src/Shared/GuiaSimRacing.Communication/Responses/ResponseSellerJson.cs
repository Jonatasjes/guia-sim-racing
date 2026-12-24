using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseSellerJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public SellerType Type { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Anúncios ativos da loja.</summary>
    public int ListingCount { get; set; }

    /// <summary>Anúncios ativos desatualizados. Sempre 0 se a loja estiver desativada.</summary>
    public int OutdatedCount { get; set; }

    /// <summary>Data (UTC) do preço mais recente da loja. Null se nunca houve coleta.</summary>
    public DateTime? LastCollectedAt { get; set; }
}
