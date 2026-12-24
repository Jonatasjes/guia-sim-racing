using GuiaSimRacing.Worker.Collectors;
using GuiaSimRacing.Worker.Collectors.MercadoLivre;
using GuiaSimRacing.Worker.Settings;
using Microsoft.Extensions.Options;
using Shouldly;
using System.Net;
using System.Text;

namespace Worker.Tests;

public class MercadoLivreCollectorTests
{
    private const string LINK = "https://www.mercadolivre.com.br/base/p/MLB1";
    private const string OFFERS = """
        {"results":[
            {"item_id":"MLB10","seller_id":7,"price":4500.5,"currency_id":"BRL","condition":"new","shipping":{"free_shipping":true}},
            {"item_id":"MLB11","seller_id":8,"price":4200,"currency_id":"BRL","condition":"new","shipping":{"free_shipping":false}},
            {"item_id":"MLB12","seller_id":9,"price":2000,"currency_id":"BRL","condition":"used"}
        ]}
        """;

    [Fact]
    public async Task UsesTheFeaturedOffer()
    {
        var winner = """{"buy_box_winner":{"item_id":"MLB10","seller_id":7,"price":4500.5,"currency_id":"BRL","condition":"new","shipping":{"free_shipping":true}}}""";

        (await Collect(LINK, winner, OFFERS)).ShouldBe(new CollectionResult.Collected(4500.5m, 0, "LOJA7"));
    }

    [Fact]
    public async Task WithoutFeaturedOffer_UsesTheCheapestNewOne()
    {
        (await Collect(LINK, """{"buy_box_winner":null}""", OFFERS)).ShouldBe(new CollectionResult.Collected(4200, null, "LOJA8"));
    }

    [Fact]
    public async Task UsesTheOfferChosenInTheLink()
    {
        (await Collect($"{LINK}?pdp_filters=item_id%3AMLB10", "{}", OFFERS)).ShouldBe(new CollectionResult.Collected(4500.5m, 0, "LOJA7"));
    }

    [Fact]
    public async Task WithoutOffers_Fails()
    {
        (await Collect(LINK, "{}", """{"results":[]}""")).ShouldBeOfType<CollectionResult.Failed>();
        (await Collect(LINK, "{}", null, HttpStatusCode.NotFound)).ShouldBeOfType<CollectionResult.Failed>();
    }

    [Fact]
    public async Task WhenAccessIsDenied_StopsInsteadOfMarkingTheListing()
    {
        await Should.ThrowAsync<CollectorUnavailableException>(() => Collect(LINK, "{}", null, HttpStatusCode.Forbidden));
        await Should.ThrowAsync<CollectorUnavailableException>(() => Collect(LINK, "{}", null, HttpStatusCode.TooManyRequests));
    }

    [Fact]
    public async Task ListingOutsideTheCatalog_IsSkipped()
    {
        (await Collect("https://produto.mercadolivre.com.br/MLB-10-base-_JM", "{}", OFFERS)).ShouldBeOfType<CollectionResult.Skipped>();
    }

    private static Task<CollectionResult> Collect(string link, string product, string? offers, HttpStatusCode offersStatus = HttpStatusCode.OK)
    {
        var handler = new FakeHandler(path => path switch
        {
            "/oauth/token" => (HttpStatusCode.OK, """{"access_token":"token"}"""),
            "/products/MLB1" => (HttpStatusCode.OK, product),
            "/products/MLB1/items" => (offersStatus, offers),
            _ when path.StartsWith("/users/") => (HttpStatusCode.OK, $$"""{"nickname":"LOJA{{path[7..]}}"}"""),
            _ => (HttpStatusCode.NotFound, null)
        });

        var settings = Options.Create(new MercadoLivreSettings { ApiUrl = "https://ml.test", ClientId = "id", ClientSecret = "secret" });

        return new MercadoLivreCollector(new MercadoLivreClient(new HttpClient(handler), settings)).Collect(new Uri(link), CancellationToken.None);
    }

    private class FakeHandler(Func<string, (HttpStatusCode Status, string? Body)> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var (status, body) = respond(request.RequestUri!.AbsolutePath);

            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body ?? "{}", Encoding.UTF8, "application/json") });
        }
    }
}
