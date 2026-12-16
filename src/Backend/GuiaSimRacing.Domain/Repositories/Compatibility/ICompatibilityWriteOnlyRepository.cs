namespace GuiaSimRacing.Domain.Repositories.Compatibility;

public interface ICompatibilityWriteOnlyRepository
{
    Task Add(Entities.Compatibility compatibility);
    void Remove(Entities.Compatibility compatibility);
}
