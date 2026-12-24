using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Domain.Repositories.Catalog;

public interface ICatalogSummaryReadOnlyRepository
{
    /// <summary>Totais do catálogo para o painel inicial, calculados no banco.</summary>
    Task<CatalogSummaryDto> GetSummary();
}
