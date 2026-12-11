namespace GuiaSimRacing.Domain.Repositories.Category;

public interface ICategoryReadOnlyRepository
{
    Task<List<Entities.Category>> GetAll();
    Task<bool> ExistsWithName(string name, Guid? ignoreId = null);
}
