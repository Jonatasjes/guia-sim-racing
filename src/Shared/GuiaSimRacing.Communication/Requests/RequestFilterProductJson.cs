using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

public class RequestFilterProductJson
{
    /// <summary>Texto buscado no nome, na marca ou no modelo (sem diferenciar maiúsculas).</summary>
    public string? Search { get; set; }

    /// <summary>Produtos de qualquer um dos tiers informados.</summary>
    public List<ProductTier>? Tiers { get; set; }

    /// <summary>Produtos que estejam em pelo menos uma das categorias informadas.</summary>
    public List<Guid>? CategoryIds { get; set; }
}
