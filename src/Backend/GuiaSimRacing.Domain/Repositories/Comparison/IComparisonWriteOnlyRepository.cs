namespace GuiaSimRacing.Domain.Repositories.Comparison;

public interface IComparisonWriteOnlyRepository
{
    Task Add(Entities.Comparison comparison);

    /// <summary>
    /// Apaga a comparação direto no banco, junto com as ligações em ComparisonProducts (cascata).
    /// Os produtos continuam existindo. Retorna false se a comparação não existir.
    /// </summary>
    Task<bool> DeleteById(Guid id);
}
