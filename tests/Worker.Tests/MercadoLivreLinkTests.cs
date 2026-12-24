using GuiaSimRacing.Worker.Collectors.MercadoLivre;
using Shouldly;

namespace Worker.Tests;

public class MercadoLivreLinkTests
{
    [Theory]
    [InlineData("https://www.mercadolivre.com.br/base-moza-r9/p/MLB25575841", "MLB25575841", null)]
    [InlineData("https://www.mercadolivre.com.br/p/MLB25575841?pdp_filters=item_id%3AMLB3912345678#wid=MLB1", "MLB25575841", "MLB3912345678")]
    [InlineData("https://www.mercadolivre.com.br/base/p/MLB25575841#polycard_client=search&wid=MLB3912345678&sid=search", "MLB25575841", "MLB3912345678")]
    [InlineData("https://produto.mercadolivre.com.br/MLB-3912345678-base-moza-r9-_JM", null, "MLB3912345678")]
    [InlineData("https://www.mercadolivre.com.br/base-moza/up/MLBU1234567", null, null)]
    [InlineData("https://mercadolivre.com/sec/1AbCdEf", null, null)]
    public void Parse(string url, string? productId, string? itemId)
    {
        MercadoLivreLink.Parse(new Uri(url)).ShouldBe(new MercadoLivreLink(productId, itemId));
    }

    [Theory]
    [InlineData("https://www.mercadolivre.com.br/p/MLB1", true)]
    [InlineData("https://produto.mercadolivre.com.br/MLB-1", true)]
    [InlineData("https://mercadolivre.com/sec/1", true)]
    [InlineData("https://www.kabum.com.br/produto/1", false)]
    [InlineData("https://falsomercadolivre.com.br/p/MLB1", false)]
    public void IsMercadoLivre(string url, bool expected)
    {
        MercadoLivreLink.IsMercadoLivre(new Uri(url)).ShouldBe(expected);
    }
}
