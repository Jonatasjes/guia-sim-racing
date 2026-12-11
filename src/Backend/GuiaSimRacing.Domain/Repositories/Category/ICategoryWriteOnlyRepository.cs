namespace GuiaSimRacing.Domain.Repositories.Category;

public interface ICategoryWriteOnlyRepository
{
    Task Add(Entities.Category category);
    Task<bool> DeleteById(Guid id);
}
