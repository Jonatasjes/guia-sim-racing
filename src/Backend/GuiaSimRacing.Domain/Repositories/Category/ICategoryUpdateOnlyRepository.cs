namespace GuiaSimRacing.Domain.Repositories.Category;

public interface ICategoryUpdateOnlyRepository
{
    Task<Entities.Category?> GetById(Guid id);
    Task<List<Entities.Category>> GetByIds(IEnumerable<Guid> ids);
}
