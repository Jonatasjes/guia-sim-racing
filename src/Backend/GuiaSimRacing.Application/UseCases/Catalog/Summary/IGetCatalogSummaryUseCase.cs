using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Catalog.Summary;

public interface IGetCatalogSummaryUseCase
{
    Task<ResponseCatalogSummaryJson> Execute();
}
