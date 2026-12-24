using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Worker;
using Shouldly;

namespace Worker.Tests;

public class PriceCollectionTests
{
    private static readonly DateTime Limit = new(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(-1, null, true)]
    [InlineData(1, null, false)]
    [InlineData(null, 1, false)]
    [InlineData(-5, 1, false)]
    [InlineData(-5, -1, true)]
    public void IsDue(int? priceHours, int? errorHours, bool expected)
    {
        var listing = new ResponseListingJson
        {
            LatestPrice = priceHours is { } hours ? new ResponsePriceJson { CollectedAt = Limit.AddHours(hours) } : null,
            LastErrorAt = errorHours is { } error ? Limit.AddHours(error) : null
        };

        PriceCollection.IsDue(listing, Limit).ShouldBe(expected);
    }
}
