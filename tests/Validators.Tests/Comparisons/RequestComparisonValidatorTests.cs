using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Comparisons;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Comparisons;

public class RequestComparisonValidatorTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(12)]
    public void Success(int productCount)
    {
        var result = new RequestComparisonValidator().Validate(RequestComparisonJsonBuilder.Build(productCount));

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Success_DraftWithoutOptionalFields()
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.Status = ComparisonStatus.Draft;
        request.Slug = null;
        request.Summary = null;
        request.Content = null;
        request.YoutubeUrl = null;

        new RequestComparisonValidator().Validate(request).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Error_WhenTitleIsEmpty(string title)
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.Title = title;

        ShouldHaveSingleError(request, ResourceMessagesException.COMPARISON_TITLE_REQUIRED);
    }

    [Theory]
    [InlineData("R5-vs-R9")]
    [InlineData("r5 vs r9")]
    [InlineData("câmbio")]
    [InlineData("-r5")]
    [InlineData("r5--r9")]
    [InlineData("r5/r9")]
    public void Error_WhenSlugIsInvalid(string slug)
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.Slug = slug;

        ShouldHaveSingleError(request, ResourceMessagesException.COMPARISON_SLUG_INVALID);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Error_WhenPublishedWithoutContent(string? content)
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.Content = content;

        ShouldHaveSingleError(request, ResourceMessagesException.COMPARISON_CONTENT_REQUIRED);
    }

    [Theory]
    [InlineData("youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://vimeo.com/123456")]
    [InlineData("javascript:alert(1)")]
    public void Error_WhenVideoIsNotYoutubeLink(string url)
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.YoutubeUrl = url;

        ShouldHaveSingleError(request, ResourceMessagesException.YOUTUBE_URL_INVALID);
    }

    [Fact]
    public void Error_WhenVideoLinkIsTooLong()
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.YoutubeUrl = "https://www.youtube.com/watch?v=" + new string('a', 500);

        ShouldHaveSingleError(request, ResourceMessagesException.YOUTUBE_URL_MAX_LENGTH);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Error_WhenThereAreNotEnoughProducts(int productCount)
    {
        var request = RequestComparisonJsonBuilder.Build(productCount);

        ShouldHaveSingleError(request, string.Format(ResourceMessagesException.COMPARISON_PRODUCTS_MIN, 2));
    }

    [Fact]
    public void Error_WhenProductIsRepeated()
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.ProductIds.Add(request.ProductIds[0]);

        ShouldHaveSingleError(request, ResourceMessagesException.COMPARISON_PRODUCTS_DUPLICATED);
    }

    [Fact]
    public void Error_WhenStatusIsInvalid()
    {
        var request = RequestComparisonJsonBuilder.Build();
        request.Status = (ComparisonStatus)99;

        ShouldHaveSingleError(request, ResourceMessagesException.COMPARISON_STATUS_INVALID);
    }

    private static void ShouldHaveSingleError(RequestComparisonJson request, string message)
    {
        var result = new RequestComparisonValidator().Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors[0].ErrorMessage.ShouldBe(message);
    }
}
