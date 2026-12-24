using GuiaSimRacing.Application.UseCases.Products.UpdateReview;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Products;

public class RequestUpdateReviewValidatorTests
{
    [Theory]
    [InlineData("<h2>Primeiras impressões</h2><p>Força <strong>suave</strong> e detalhada.</p>")]
    [InlineData("Texto simples, sem marcação.")]
    [InlineData(null)]
    [InlineData("")]
    public void Success(string? content)
    {
        var result = new RequestUpdateReviewValidator().Validate(new RequestUpdateReviewJson { ReviewContent = content });

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_WhenTooLong()
    {
        var content = new string('a', RequestUpdateReviewValidator.CONTENT_MAX_LENGTH + 1);

        var result = new RequestUpdateReviewValidator().Validate(new RequestUpdateReviewJson { ReviewContent = content });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors[0].ErrorMessage.ShouldBe(
            string.Format(ResourceMessagesException.REVIEW_CONTENT_MAX_LENGTH, RequestUpdateReviewValidator.CONTENT_MAX_LENGTH));
    }
}
