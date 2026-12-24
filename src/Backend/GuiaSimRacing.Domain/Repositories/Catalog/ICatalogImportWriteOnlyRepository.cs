using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Domain.Repositories.Catalog;

public interface ICatalogImportWriteOnlyRepository
{
    Task Add(CatalogImport catalogImport);
}
