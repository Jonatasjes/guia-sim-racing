using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Products;

public class RequestFilterProductValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new RequestFilterProductValidator();

        var request = RequestFilterProductJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_WhenNoFilterIsSent()
    {
        var validator = new RequestFilterProductValidator();

        var result = validator.Validate(new RequestFilterProductJson());

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_WhenMinEqualsMax()
    {
        var validator = new RequestFilterProductValidator();

        var request = RequestFilterProductJsonBuilder.Build();
        request.MinPeakTorqueNm = 8;
        request.MaxPeakTorqueNm = 8;
        request.MinLoadCellCapacityKg = 100;
        request.MaxLoadCellCapacityKg = 100;
        request.MinPrice = 1000;
        request.MaxPrice = 1000;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_WhenSearchIsTooLong()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.Search = new string('a', RequestFilterProductValidator.SEARCH_MAX_LENGTH + 1);

        AssertSingleError(request, ResourceMessagesException.FILTER_SEARCH_MAX_LENGTH);
    }

    [Fact]
    public void Error_WhenProductTypeIsInvalid()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.ProductTypes = [(ProductType)999];

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_INVALID);
    }

    [Fact]
    public void Error_WhenPlatformIsInvalid()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.Platforms = [(Platform)999];

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_INVALID);
    }

    [Fact]
    public void Error_WhenMinPeakTorqueIsNegative()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinPeakTorqueNm = -1;

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_NEGATIVE);
    }

    [Fact]
    public void Error_WhenMaxLoadCellIsNegative()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinLoadCellCapacityKg = null;
        request.MaxLoadCellCapacityKg = -1;

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_NEGATIVE);
    }

    [Fact]
    public void Error_WhenMinPeakTorqueIsGreaterThanMax()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinPeakTorqueNm = 20;
        request.MaxPeakTorqueNm = 10;

        AssertSingleError(request, ResourceMessagesException.FILTER_PEAK_TORQUE_RANGE_INVALID);
    }

    [Fact]
    public void Error_WhenMinLoadCellIsGreaterThanMax()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinLoadCellCapacityKg = 200;
        request.MaxLoadCellCapacityKg = 100;

        AssertSingleError(request, ResourceMessagesException.FILTER_LOAD_CELL_RANGE_INVALID);
    }

    [Fact]
    public void Error_WhenMinPriceIsNegative()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinPrice = -1;

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_NEGATIVE);
    }

    [Fact]
    public void Error_WhenMinPriceIsGreaterThanMax()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.MinPrice = 2000;
        request.MaxPrice = 1000;

        AssertSingleError(request, ResourceMessagesException.FILTER_PRICE_RANGE_INVALID);
    }

    [Fact]
    public void Error_WhenSortIsInvalid()
    {
        var request = RequestFilterProductJsonBuilder.Build();
        request.Sort = (ProductSort)999;

        AssertSingleError(request, ResourceMessagesException.FILTER_VALUE_INVALID);
    }

    private static void AssertSingleError(RequestFilterProductJson request, string expectedMessage)
    {
        var result = new RequestFilterProductValidator().Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(expectedMessage));
        });
    }
}
