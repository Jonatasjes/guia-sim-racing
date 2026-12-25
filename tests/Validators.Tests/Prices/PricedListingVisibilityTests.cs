using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Enums;
using Shouldly;

namespace Validators.Tests.Prices;

public class PricedListingVisibilityTests
{
    [Theory]
    [InlineData(ListingStatus.Current, true)]
    [InlineData(ListingStatus.OutOfStock, true)]
    [InlineData(ListingStatus.Outdated, true)]
    [InlineData(ListingStatus.Suspicious, false)]
    [InlineData(ListingStatus.NoPrice, false)]
    [InlineData(ListingStatus.Inactive, false)]
    public void IsVisible(ListingStatus status, bool expected)
    {
        new PricedListing(null!, status).IsVisible.ShouldBe(expected);
    }
}
