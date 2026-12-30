namespace GuiaSimRacing.Domain.Repositories.Setup;

public interface ISetupReadOnlyRepository
{
    /// <summary>
    /// Todos os setups, do alterado mais recentemente para o mais antigo, com os produtos e os componentes
    /// deles, sem rastreamento.
    /// </summary>
    /// <param name="onlyVisible">true: só os publicados e completos, que o site mostra, sem os opcionais desativados.</param>
    Task<List<Entities.Setup>> GetAll(bool onlyVisible);

    /// <summary>O setup com os produtos e os componentes deles, sem rastreamento. Null se não existir.</summary>
    Task<Entities.Setup?> GetById(Guid id);

    /// <summary>O mesmo que <see cref="GetById"/>, pelo slug. Null se não existir ou se o site não puder mostrar. Opcionais desativados não vêm.</summary>
    Task<Entities.Setup?> GetVisibleBySlug(string slug);

    /// <param name="ignoredId">Setup que está sendo editado e pode manter o próprio slug.</param>
    Task<bool> ExistsBySlug(string slug, Guid? ignoredId);
}
