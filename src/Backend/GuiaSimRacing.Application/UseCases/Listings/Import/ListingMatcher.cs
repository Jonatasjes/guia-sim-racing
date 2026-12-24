using GuiaSimRacing.Domain.Links;

namespace GuiaSimRacing.Application.UseCases.Listings.Import;

/// <param name="SoldBy">Quem vendia no último preço. Null em loja própria ou se ainda não há preço.</param>
/// <param name="HasPrice">Se já tem algum preço, ou seja, se dá para saber quem vende.</param>
public record ListingCandidate(Guid Id, Guid SellerId, ListingLink Link, string? SoldBy, bool HasPrice);

/// <summary>Descobre se uma linha da planilha é de um anúncio que já existe no produto.</summary>
public static class ListingMatcher
{
    /// <param name="candidates">Anúncios do produto.</param>
    public static ListingCandidate? Find(IEnumerable<ListingCandidate> candidates, Guid sellerId, ListingLink link, string? soldBy)
    {
        var sameSeller = candidates.Where(candidate => candidate.SellerId == sellerId).ToList();
        var samePage = sameSeller.Where(candidate => candidate.Link.IsSameCatalogPage(link)).ToList();

        // O vendedor vem antes do link: na página de catálogo, vários vendedores dividem o mesmo endereço.
        return samePage.FirstOrDefault(candidate => candidate.HasPrice && string.Equals(candidate.SoldBy, soldBy, StringComparison.OrdinalIgnoreCase))
            ?? sameSeller.FirstOrDefault(candidate => candidate.Link.IsSameListing(link))
            ?? samePage.FirstOrDefault(candidate => candidate.HasPrice == false);
    }
}
