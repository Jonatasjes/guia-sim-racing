namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductWriteOnlyRepository
{
    Task Add(Entities.Product product);

    /// <summary>
    /// Apaga o produto direto no banco, junto com os vínculos em ProductComponents (cascata).
    /// Os componentes continuam existindo. Retorna false se o produto não existir.
    /// </summary>
    Task<bool> DeleteById(Guid id);
}
