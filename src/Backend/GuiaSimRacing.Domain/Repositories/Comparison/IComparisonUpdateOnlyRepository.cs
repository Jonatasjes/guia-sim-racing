namespace GuiaSimRacing.Domain.Repositories.Comparison;

public interface IComparisonUpdateOnlyRepository
{
    /// <summary>A comparação com as ligações com os produtos (sem os dados deles), com rastreamento. Null se não existir.</summary>
    Task<Entities.Comparison?> GetById(Guid id);
}
