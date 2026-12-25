using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Domain.Repositories.Listing;

public interface IListingReadOnlyRepository
{
    /// <summary>
    /// Todos os anúncios (ativos e inativos) com a loja e o preço mais recente, sem rastreamento.
    /// </summary>
    Task<List<CurrentListingDto>> GetCurrent();

    /// <summary>O mesmo que <see cref="GetCurrent()"/>, só do produto.</summary>
    Task<List<CurrentListingDto>> GetCurrent(Guid productId);

    /// <summary>O mesmo que <see cref="GetCurrent()"/>, só dos produtos informados.</summary>
    Task<List<CurrentListingDto>> GetCurrent(List<Guid> productIds);

    /// <summary>
    /// Os preços coletados a partir da data em todos os anúncios do produto, do mais antigo para o
    /// mais novo, sem rastreamento.
    /// </summary>
    Task<List<Entities.PriceSnapshot>> GetPriceHistory(Guid productId, DateTime since);

    /// <summary>Cada vendedor informado nos preços da loja e em quantos preços ele aparece.</summary>
    Task<Dictionary<string, int>> GetSoldByCounts(Guid sellerId);
}
