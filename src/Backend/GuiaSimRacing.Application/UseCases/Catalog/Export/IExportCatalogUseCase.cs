namespace GuiaSimRacing.Application.UseCases.Catalog.Export;

public interface IExportCatalogUseCase
{
    /// <summary>A planilha do catálogo (.xlsx) com tudo o que está no banco.</summary>
    Task<byte[]> Execute();
}
