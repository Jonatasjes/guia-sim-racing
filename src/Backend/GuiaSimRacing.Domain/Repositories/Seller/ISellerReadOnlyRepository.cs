namespace GuiaSimRacing.Domain.Repositories.Seller;

public interface ISellerReadOnlyRepository
{
    /// <summary>Todas as lojas em ordem alfabética, sem rastreamento.</summary>
    Task<List<Entities.Seller>> GetAll();

    Task<bool> ExistsById(Guid id);

    /// <summary>Compara sem diferenciar maiúsculas.</summary>
    /// <param name="ignoredId">Loja que está sendo editada e pode manter o próprio nome.</param>
    Task<bool> ExistsByName(string name, Guid? ignoredId);
}
