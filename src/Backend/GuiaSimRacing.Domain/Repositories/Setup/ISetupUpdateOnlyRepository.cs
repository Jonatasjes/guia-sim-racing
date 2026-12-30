namespace GuiaSimRacing.Domain.Repositories.Setup;

public interface ISetupUpdateOnlyRepository
{
    /// <summary>O setup com as ligações com os produtos (sem os dados deles), com rastreamento. Null se não existir.</summary>
    Task<Entities.Setup?> GetById(Guid id);
}
