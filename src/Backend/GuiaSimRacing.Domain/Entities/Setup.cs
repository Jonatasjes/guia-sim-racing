using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>
/// Conjunto de produtos escolhidos para usar juntos. O preço não é guardado: é a soma do melhor preço atual
/// de cada produto.
/// </summary>
public class Setup : EntityBase
{
    /// <summary>Endereço do setup no site (ex.: primeiro-direct-drive). Único.</summary>
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }

    /// <summary>Por que estes produtos, em HTML.</summary>
    public string? Content { get; set; }
    public SetupStatus Status { get; set; } = SetupStatus.Draft;

    /// <summary>
    /// Onde o conjunto funciona. É escolhido no admin, porque um periférico ligado na base funciona onde ela
    /// funciona, mesmo que a ficha dele diga só PC.
    /// </summary>
    public Platform Platforms { get; set; }

    /// <summary>
    /// Quantos produtos o setup tinha ao ser salvo. Excluir um produto do catálogo tira ele do setup; por este
    /// número dá para saber que falta um.
    /// </summary>
    public short ProductCount { get; private set; }

    /// <summary>Última vez que o setup foi salvo, em UTC.</summary>
    public DateTime UpdatedAt { get; set; }
    public ICollection<SetupProduct> Products { get; set; } = [];

    /// <summary>
    /// Se todos os produtos escolhidos ainda existem e estão ativados. Sem um deles, o conjunto não é mais o
    /// que foi recomendado e sai do site até ser salvo de novo. Os produtos precisam estar carregados.
    /// </summary>
    public bool IsComplete() =>
        ProductCount > 0 && Products.Count(setupProduct => setupProduct.Product.IsActive) == ProductCount;

    /// <summary>Deixa os produtos iguais aos informados, na mesma ordem, mexendo só no que mudou.</summary>
    public void SetProducts(List<Guid> productIds)
    {
        foreach (var current in Products.ToList())
        {
            if (productIds.Contains(current.ProductId) == false)
                Products.Remove(current);
        }

        for (var index = 0; index < productIds.Count; index++)
        {
            var current = Products.FirstOrDefault(setupProduct => setupProduct.ProductId == productIds[index]);

            if (current is null)
                Products.Add(new SetupProduct { ProductId = productIds[index], DisplayOrder = (short)index });
            else
                current.DisplayOrder = (short)index;
        }

        ProductCount = (short)productIds.Count;
    }
}
