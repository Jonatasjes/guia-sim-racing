namespace GuiaSimRacing.Domain.Repositories.Comparison;

public interface IComparisonReadOnlyRepository
{
    /// <summary>
    /// Uma página das comparações (rascunhos e publicadas), da alterada mais recentemente para a
    /// mais antiga, com os produtos e os componentes deles, sem rastreamento. Com productId, só as
    /// que têm esse produto.
    /// </summary>
    /// <param name="onlyVisible">true: só as visíveis no site, sem os produtos desativados.</param>
    Task<(int TotalCount, List<Entities.Comparison> Items)> GetPaginated(int page, int pageSize, Guid? productId, bool onlyVisible);

    /// <summary>A comparação com os produtos e os componentes deles, sem rastreamento. Null se não existir.</summary>
    Task<Entities.Comparison?> GetById(Guid id);

    /// <summary>
    /// A comparação visível no site com esse slug, com os produtos, os componentes (já com os dados
    /// do tipo de cada um) e as peças combinadas, sem rastreamento. Null se não existir ou não estiver visível.
    /// Os produtos desativados não vêm.
    /// </summary>
    Task<Entities.Comparison?> GetVisibleBySlug(string slug);

    /// <summary>
    /// As comparações visíveis no site em que o produto aparece, da alterada mais recentemente para
    /// a mais antiga, com os produtos ativos e os componentes deles, sem rastreamento.
    /// </summary>
    Task<List<Entities.Comparison>> GetVisibleByProductId(Guid productId);

    /// <param name="ignoredId">Comparação que está sendo editada e pode manter o próprio slug.</param>
    Task<bool> ExistsBySlug(string slug, Guid? ignoredId);
}
