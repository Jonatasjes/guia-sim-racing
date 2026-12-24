using GuiaSimRacing.Application.UseCases.Listings.Import;
using GuiaSimRacing.Domain.Links;
using Shouldly;

namespace Validators.Tests.Listings;

public class ListingMatcherTests
{
    private const string CATALOG = "https://www.mercadolivre.com.br/base-r9/p/MLB25";
    private const string ITEM = "https://produto.mercadolivre.com.br/MLB-123456-volante-moza-_JM";

    private static readonly Guid SELLER = Guid.NewGuid();

    [Theory]
    [InlineData(ITEM, ITEM + "#position=3&tracking_id=abc", true)]
    [InlineData(ITEM, "https://produto.mercadolivre.com.br/MLB-123457-volante-moza-_JM", false)]
    [InlineData(CATALOG + "?pdp_filters=item_id%3AMLB9", CATALOG + "#wid=MLB9&sid=search", true)]
    [InlineData(CATALOG + "?pdp_filters=item_id%3AMLB9", CATALOG + "#wid=MLB8", false)]
    [InlineData(CATALOG, CATALOG + "#sid=search", false)]
    [InlineData("https://www.mercadolivre.com.br/base/up/MLBU1", "https://www.mercadolivre.com.br/base/up/MLBU1#x=1", true)]
    [InlineData("https://www.kabum.com.br/produto/1/base", "http://kabum.com.br/produto/1/base/?utm_source=x&gclid=1", true)]
    [InlineData("https://loja.com.br/base?cor=preto&v=2", "https://loja.com.br/base?v=2&cor=preto&utm_medium=y", true)]
    [InlineData("https://loja.com.br/base?cor=preto", "https://loja.com.br/base?cor=azul", false)]
    public void IsSameListing(string first, string second, bool expected)
    {
        new ListingLink(first).IsSameListing(new ListingLink(second)).ShouldBe(expected);
        new ListingLink(second).IsSameListing(new ListingLink(first)).ShouldBe(expected);
    }

    [Fact]
    public void Find_InCatalogPage_UsesTheSeller()
    {
        var interfy = Candidate(CATALOG, "INTERFY");
        var other = Candidate(CATALOG + "#a=1", "Outra");

        Find([interfy, other], CATALOG + "#b=2", "outra").ShouldBe(other);
        Find([interfy, other], CATALOG + "#b=2", "Nova").ShouldBeNull();
    }

    [Fact]
    public void Find_WhenSellerChangedInTheSameLink()
    {
        var listing = Candidate(CATALOG, "INTERFY");

        Find([listing], CATALOG, "Outra").ShouldBe(listing);
    }

    [Fact]
    public void Find_InCatalogPage_WhenListingHasNoPriceYet()
    {
        var listing = Candidate(CATALOG, null);

        Find([listing], CATALOG + "#a=1", "INTERFY").ShouldBe(listing);
    }

    [Fact]
    public void Find_IgnoresOtherSellers()
    {
        ListingMatcher.Find([Candidate(ITEM, "INTERFY")], Guid.NewGuid(), new ListingLink(ITEM), "INTERFY").ShouldBeNull();
    }

    private static ListingCandidate Candidate(string url, string? soldBy) =>
        new(Guid.NewGuid(), SELLER, new ListingLink(url), soldBy, HasPrice: soldBy is not null);

    private static ListingCandidate? Find(ListingCandidate[] candidates, string url, string soldBy) =>
        ListingMatcher.Find(candidates, SELLER, new ListingLink(url), soldBy);
}
