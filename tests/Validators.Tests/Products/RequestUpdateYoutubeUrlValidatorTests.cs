using GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Products;

public class RequestUpdateYoutubeUrlValidatorTests
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ")]
    [InlineData("https://m.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ")]
    [InlineData("http://youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("  https://youtu.be/dQw4w9WgXcQ  ")]
    public void Success(string url)
    {
        var result = new RequestUpdateYoutubeUrlValidator().Validate(new RequestUpdateYoutubeUrlJson { YoutubeUrl = url });

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Success_WhenEmpty_RemovesTheVideo(string? url)
    {
        var result = new RequestUpdateYoutubeUrlValidator().Validate(new RequestUpdateYoutubeUrlJson { YoutubeUrl = url });

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://vimeo.com/123456")]
    [InlineData("https://youtube.com.golpe.com/watch?v=1")]
    [InlineData("ftp://youtube.com/watch?v=1")]
    [InlineData("javascript:alert(1)")]
    public void Error_WhenNotYoutubeLink(string url)
    {
        var result = new RequestUpdateYoutubeUrlValidator().Validate(new RequestUpdateYoutubeUrlJson { YoutubeUrl = url });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors[0].ErrorMessage.ShouldBe(ResourceMessagesException.YOUTUBE_URL_INVALID);
    }

    [Fact]
    public void Error_WhenTooLong()
    {
        var url = "https://www.youtube.com/watch?v=" + new string('a', RequestUpdateYoutubeUrlValidator.URL_MAX_LENGTH);

        var result = new RequestUpdateYoutubeUrlValidator().Validate(new RequestUpdateYoutubeUrlJson { YoutubeUrl = url });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.ErrorMessage == ResourceMessagesException.YOUTUBE_URL_MAX_LENGTH);
    }
}
