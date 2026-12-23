using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Images;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Images;

public class RequestAddImagesValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = RequestAddImagesJsonBuilder.Build();

        var result = new RequestAddImagesValidator().Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_WhenUrlUsesHttp()
    {
        var request = new RequestAddImagesJson { ImageUrls = ["http://images.example.com/1.webp"] };

        var result = new RequestAddImagesValidator().Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("/GTX2-BLK300BLK-img-01.png")]
    [InlineData("/images/products/kit-g923.webp")]
    public void Success_WhenUrlIsRootRelativePath(string url)
    {
        var request = new RequestAddImagesJson { ImageUrls = [url] };

        var result = new RequestAddImagesValidator().Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_WhenListIsEmpty()
    {
        var request = new RequestAddImagesJson { ImageUrls = [] };

        AssertSingleError(request, ResourceMessagesException.IMAGES_REQUIRED);
    }

    [Theory]
    [InlineData("")]
    [InlineData("imagem.webp")]
    [InlineData("ftp://images.example.com/1.webp")]
    [InlineData("javascript:alert(1)")]
    [InlineData("//images.example.com/1.webp")]
    [InlineData("/imagem com espaco.webp")]
    [InlineData("/pasta\\imagem.webp")]
    public void Error_WhenUrlIsInvalid(string url)
    {
        var request = RequestAddImagesJsonBuilder.Build(count: 1);
        request.ImageUrls.Add(url);

        AssertSingleError(request, ResourceMessagesException.PRODUCT_IMAGE_URL_INVALID);
    }

    [Fact]
    public void Error_WhenUrlIsTooLong()
    {
        var url = "https://images.example.com/" + new string('a', RequestAddImagesValidator.URL_MAX_LENGTH);
        var request = new RequestAddImagesJson { ImageUrls = [url] };

        AssertSingleError(request, ResourceMessagesException.IMAGE_URL_MAX_LENGTH);
    }

    private static void AssertSingleError(RequestAddImagesJson request, string expectedMessage)
    {
        var result = new RequestAddImagesValidator().Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(expectedMessage));
        });
    }
}
