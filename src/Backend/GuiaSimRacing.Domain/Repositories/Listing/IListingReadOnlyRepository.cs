using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Domain.Repositories.Listing;

public interface IListingReadOnlyRepository
{
    /// <summary>
    /// Os anúncios (ativos e inativos) com a loja e o preço mais recente, sem rastreamento.
    /// Com productId, só os desse produto.
    /// </summary>
    Task<List<CurrentListingDto>> GetCurrent(Guid? productId = null);

    /// <summary>
    /// Os preços coletados a partir da data em todos os anúncios do produto, do mais antigo para o
    /// mais novo, sem rastreamento.
    /// </summary>
    Task<List<Entities.PriceSnapshot>> GetPriceHistory(Guid productId, DateTime since);

    /// <summary>Cada vendedor informado nos preços da loja e em quantos preços ele aparece.</summary>
    Task<Dictionary<string, int>> GetSoldByCounts(Guid sellerId);
}
