using GuiaSimRacing.Application.UseCases.Listings;
using GuiaSimRacing.Application.UseCases.Sellers;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using Shouldly;

namespace Validators.Tests.Prices;

public class RequestSellerAndListingValidatorTests
{
    [Theory]
    [InlineData("KaBuM", "https://www.kabum.com.br", true)]
    [InlineData("KaBuM", null, true)]
    [InlineData("", null, false)]
    [InlineData("   ", null, false)]
    [InlineData("KaBuM", "www.kabum.com.br", false)]
    [InlineData("KaBuM", "ftp://kabum.com.br", false)]
    public void Seller(string name, string? websiteUrl, bool isValid)
    {
        var request = new RequestSellerJson { Name = name, WebsiteUrl = websiteUrl };

        new RequestSellerValidator().Validate(request).IsValid.ShouldBe(isValid);
    }

    [Theory]
    [InlineData(SellerType.Store, true)]
    [InlineData(SellerType.Marketplace, true)]
    [InlineData((SellerType)99, false)]
    public void SellerTypes(SellerType type, bool isValid)
    {
        new RequestSellerValidator().Validate(new RequestSellerJson { Name = "Loja", Type = type }).IsValid.ShouldBe(isValid);
    }

    [Theory]
    [InlineData("https://loja.com.br/r9", true)]
    [InlineData("", false)]
    [InlineData("/r9", false)]
    public void Listing(string url, bool isValid)
    {
        var request = new RequestListingJson { SellerId = Guid.NewGuid(), Url = url };

        new RequestListingValidator().Validate(request).IsValid.ShouldBe(isValid);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("https://mercadolivre.com/sec/abc", true)]
    [InlineData("mercadolivre.com/sec/abc", false)]
    public void ListingAffiliateUrl(string? affiliateUrl, bool isValid)
    {
        var request = new RequestListingJson { SellerId = Guid.NewGuid(), Url = "https://loja.com.br/r9", AffiliateUrl = affiliateUrl };

        new RequestListingValidator().Validate(request).IsValid.ShouldBe(isValid);
    }
}
