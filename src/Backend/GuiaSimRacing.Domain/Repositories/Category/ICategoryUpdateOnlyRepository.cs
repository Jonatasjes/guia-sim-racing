namespace GuiaSimRacing.Domain.Repositories.Category;

public interface ICategoryUpdateOnlyRepository
{
    Task<List<Entities.Category>> GetByIds(IEnumerable<Guid> ids);
}
