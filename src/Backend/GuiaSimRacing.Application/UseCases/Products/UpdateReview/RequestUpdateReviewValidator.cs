using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateReview;

public class RequestUpdateReviewValidator : AbstractValidator<RequestUpdateReviewJson>
{
    /// <summary>Folga grande para um artigo longo com marcação HTML.</summary>
    public const int CONTENT_MAX_LENGTH = 100_000;

    public RequestUpdateReviewValidator()
    {
        RuleFor(request => request.ReviewContent)
            .MaximumLength(CONTENT_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.REVIEW_CONTENT_MAX_LENGTH, CONTENT_MAX_LENGTH));
    }
}
