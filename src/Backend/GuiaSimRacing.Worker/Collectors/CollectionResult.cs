namespace GuiaSimRacing.Worker.Collectors;

public abstract record CollectionResult
{
    /// <param name="CashPrice">Preço em reais.</param>
    /// <param name="ShippingPrice">0 é frete grátis; null é frete desconhecido.</param>
    /// <param name="SoldBy">Quem vende, em marketplace.</param>
    public sealed record Collected(decimal CashPrice, decimal? ShippingPrice, string? SoldBy) : CollectionResult;

    /// <summary>O anúncio tem um problema que precisa ser visto no admin. Ele fica como desatualizado.</summary>
    public sealed record Failed(string Message) : CollectionResult;

    /// <summary>
    /// Não dá para coletar este link, mas não há nada errado com ele. O anúncio continua com o preço
    /// lançado à mão.
    /// </summary>
    public sealed record Skipped(string Reason) : CollectionResult;
}

/// <summary>
/// A loja não pode ser lida agora (credencial inválida, acesso negado, limite de consultas ou fora do ar).
/// A rodada dela para aqui, sem marcar erro nos anúncios.
/// </summary>
public class CollectorUnavailableException(string message, Exception? innerException = null) : Exception(message, innerException);
