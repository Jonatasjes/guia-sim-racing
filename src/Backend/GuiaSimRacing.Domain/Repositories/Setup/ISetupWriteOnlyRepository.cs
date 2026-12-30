namespace GuiaSimRacing.Domain.Repositories.Setup;

public interface ISetupWriteOnlyRepository
{
    Task Add(Entities.Setup setup);

    /// <summary>
    /// Apaga o setup direto no banco, junto com as ligações em SetupProducts (cascata). Os produtos continuam
    /// existindo. Retorna false se o setup não existir.
    /// </summary>
    Task<bool> DeleteById(Guid id);
}
