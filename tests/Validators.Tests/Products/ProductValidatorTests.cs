using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Products;

public class ProductValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_WhenOptionalFieldsAreEmpty()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Brand = null;
        request.Model = null;
        request.CategoryIds = [];
        request.ReviewContent = null;
        request.YoutubeUrl = null;
        request.ImageUrl = null;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenNameIsEmpty()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Name = string.Empty;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.NAME_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenNameIsTooLong()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Name = new string('a', 201);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_NAME_MAX_LENGTH));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenBrandIsTooLong()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Brand = new string('a', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_BRAND_MAX_LENGTH));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenModelIsTooLong()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Model = new string('a', 151);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_MODEL_MAX_LENGTH));
        });
    }


    [Fact]
    public void Validate_ShouldHaveError_WhenTierIsInvalid()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.Tier = (ProductTier)99;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_TIER_INVALID));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenYoutubeUrlIsNotAUrl()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.YoutubeUrl = "not a url";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_YOUTUBE_URL_INVALID));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenYoutubeUrlIsNotHttp()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.YoutubeUrl = "ftp://youtube.com/video";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_YOUTUBE_URL_INVALID));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenImageUrlIsNotAUrl()
    {
        var validator = new ProductValidator();

        var request = RequestProductJsonBuilder.Build();
        request.ImageUrl = "not a url";

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.PRODUCT_IMAGE_URL_INVALID));
        });
    }
}
