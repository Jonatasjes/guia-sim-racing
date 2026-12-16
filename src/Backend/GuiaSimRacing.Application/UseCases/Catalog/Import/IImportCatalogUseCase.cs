using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import;

public interface IImportCatalogUseCase
{
    Task<ResponseImportCatalogJson> Execute(Stream? file);
}
