using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using Shouldly;

namespace Validators.Tests.Prices;

public class ProductPricingTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void BestAndAverage_UseTheLowestPriceOfEachSeller()
    {
        var seller = new Seller { Name = "A" };

        var pricing = Calculate(Build(1000, seller), Build(1300, seller), Build(1200));

        pricing.Best!.Current.LatestPrice!.CashPrice.ShouldBe(1000);
        pricing.Average.ShouldBe(1100);
        pricing.SellerCount.ShouldBe(2);
    }

    [Fact]
    public void Best_WhenTied_PrefersTheLowestKnownShipping()
    {
        var unknown = Build(1000);
        var expensive = Build(1000);
        expensive.LatestPrice!.ShippingPrice = 80;
        var free = Build(1000);
        free.LatestPrice!.ShippingPrice = 0;

        Calculate(unknown, expensive, free).Best!.Current.ShouldBe(free);
    }

    [Fact]
    public void OnlyValidListingsCount()
    {
        var outOfStock = Build(900);
        outOfStock.LatestPrice!.InStock = false;
        var inactive = Build(900);
        inactive.Listing.IsActive = false;
        var inactiveSeller = Build(900, new Seller { Name = "B", IsActive = false });
        var withError = Build(900);
        withError.Listing.LastErrorAt = Now;
        var old = Build(900, daysAgo: 8);
        var withoutPrice = Build(900) with { LatestPrice = null };

        var pricing = Calculate(outOfStock, inactive, inactiveSeller, withError, old, withoutPrice, Build(1000));

        pricing.Best!.Current.LatestPrice!.CashPrice.ShouldBe(1000);
        pricing.Average.ShouldBe(1000);
        pricing.OutdatedCount.ShouldBe(2);
        pricing.Listings.Select(listing => listing.Status).ShouldBe([
            ListingStatus.OutOfStock, ListingStatus.Inactive, ListingStatus.Inactive,
            ListingStatus.Outdated, ListingStatus.Outdated, ListingStatus.NoPrice, ListingStatus.Current]);
    }

    [Theory]
    [InlineData(7, ListingStatus.Current)]
    [InlineData(8, ListingStatus.Outdated)]
    public void Outdated_AfterSevenDays(int daysAgo, ListingStatus expected)
    {
        Calculate(Build(1000, daysAgo: daysAgo)).Listings[0].Status.ShouldBe(expected);
    }

    [Fact]
    public void CollectionError_IsResolvedByANewerPrice()
    {
        var listing = Build(1000);
        listing.Listing.LastErrorAt = Now.AddDays(-2);

        Calculate(listing).Listings[0].Status.ShouldBe(ListingStatus.Current);
    }

    [Theory]
    [InlineData(new[] { 600, 1000 }, 1)]
    [InlineData(new[] { 601, 1000 }, 0)]
    [InlineData(new[] { 500, 1000, 1100 }, 1)]
    // Um preço alto demais não torna suspeitos os que estão certos.
    [InlineData(new[] { 900, 950, 5000 }, 0)]
    [InlineData(new[] { 100 }, 0)]
    public void Suspicious_WhenFarBelowTheOthers(int[] prices, int expected)
    {
        Calculate(prices.Select(price => Build(price)).ToArray()).SuspiciousCount.ShouldBe(expected);
    }

    [Fact]
    public void Suspicious_OnlyCountsAfterConfirmed()
    {
        var suspicious = Build(500);

        var before = Calculate(suspicious, Build(1000));
        before.Best!.Current.LatestPrice!.CashPrice.ShouldBe(1000);
        before.Average.ShouldBe(1000);

        suspicious.LatestPrice!.IsConfirmed = true;

        var after = Calculate(suspicious, Build(1000));
        after.Best!.Current.LatestPrice!.CashPrice.ShouldBe(500);
        after.Average.ShouldBe(750);
    }

    [Fact]
    public void WithoutListings_ThereIsNoPrice()
    {
        var pricing = Calculate();

        pricing.Best.ShouldBeNull();
        pricing.Average.ShouldBeNull();
        pricing.LastCollectedAt.ShouldBeNull();
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(1000, 1000, true)]
    [InlineData(1001, null, false)]
    [InlineData(null, 999, false)]
    [InlineData(900, 1100, true)]
    public void IsBestPriceBetween_IncludesTheLimits(int? min, int? max, bool expected)
    {
        // O preço de 1200 não conta: vale o melhor.
        Calculate(Build(1000), Build(1200)).IsBestPriceBetween(min, max).ShouldBe(expected);
    }

    [Fact]
    public void IsBestPriceBetween_WithoutCurrentPrice_IsFalse()
    {
        Calculate(Build(1000, daysAgo: 8)).IsBestPriceBetween(null, null).ShouldBeFalse();
    }

    private static ProductPricing Calculate(params CurrentListingDto[] listings) => new(listings, Now);

    private static CurrentListingDto Build(decimal cashPrice, Seller? seller = null, int daysAgo = 1)
    {
        return new CurrentListingDto(
            new Listing(),
            seller ?? new Seller { Name = "Loja" },
            new PriceSnapshot { CashPrice = cashPrice, CollectedAt = Now.AddDays(-daysAgo) });
    }
}
