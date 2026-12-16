namespace GuiaSimRacing.Domain.Repositories.Component;

public interface IComponentWriteOnlyRepository
{
    Task Add(Entities.Component component);
}
