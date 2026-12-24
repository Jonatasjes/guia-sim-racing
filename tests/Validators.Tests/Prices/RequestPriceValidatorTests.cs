using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Listings.AddPrice;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Prices;

public class RequestPriceValidatorTests
{
    [Fact]
    public void Success()
    {
        new RequestPriceValidator().Validate(RequestPriceJsonBuilder.Build()).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_OnlyCashPrice()
    {
        new RequestPriceValidator().Validate(new RequestPriceJson { CashPrice = 4299.9m }).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10.999)]
    [InlineData(100000000)]
    public void Error_WhenCashPriceIsInvalid(decimal price)
    {
        var request = RequestPriceJsonBuilder.Build();
        request.CashPrice = price;

        ShouldHaveSingleError(request, ResourceMessagesException.PRICE_VALUE_INVALID);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Error_WhenInstallmentIsIncomplete(bool withoutCount)
    {
        var request = RequestPriceJsonBuilder.Build();

        if (withoutCount)
            request.InstallmentCount = null;
        else
            request.InstallmentPrice = null;

        ShouldHaveSingleError(request, ResourceMessagesException.PRICE_INSTALLMENTS_INVALID);
    }

    [Fact]
    public void Error_WhenShippingIsNegative()
    {
        var request = RequestPriceJsonBuilder.Build();
        request.ShippingPrice = -1;

        ShouldHaveSingleError(request, ResourceMessagesException.PRICE_SHIPPING_INVALID);
    }

    [Fact]
    public void Error_WhenSoldByIsTooLong()
    {
        var request = RequestPriceJsonBuilder.Build();
        request.SoldBy = new string('a', RequestPriceValidator.SOLD_BY_MAX_LENGTH + 1);

        ShouldHaveSingleError(request, string.Format(ResourceMessagesException.PRICE_SOLD_BY_MAX_LENGTH, RequestPriceValidator.SOLD_BY_MAX_LENGTH));
    }

    [Fact]
    public void Error_WhenCollectedAtIsInTheFuture()
    {
        var request = RequestPriceJsonBuilder.Build();
        request.CollectedAt = DateTimeOffset.UtcNow.AddHours(1);

        ShouldHaveSingleError(request, ResourceMessagesException.PRICE_COLLECTED_AT_FUTURE);
    }

    private static void ShouldHaveSingleError(RequestPriceJson request, string message)
    {
        var result = new RequestPriceValidator().Validate(request);

        result.Errors.ShouldHaveSingleItem();
        result.Errors[0].ErrorMessage.ShouldBe(message);
    }
}
