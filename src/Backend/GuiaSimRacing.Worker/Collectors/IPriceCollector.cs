namespace GuiaSimRacing.Worker.Collectors;

/// <summary>Sabe ler o preço dos anúncios de uma loja. Cada loja nova é um coletor novo.</summary>
public interface IPriceCollector
{
    /// <summary>Se o link é da loja deste coletor.</summary>
    bool CanCollect(Uri url);

    /// <summary>Lê o preço atual do anúncio.</summary>
    /// <exception cref="CollectorUnavailableException">A loja toda está inacessível, e não só este anúncio.</exception>
    Task<CollectionResult> Collect(Uri url, CancellationToken cancellationToken);
}
