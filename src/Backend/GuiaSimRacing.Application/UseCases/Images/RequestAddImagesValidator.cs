using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Images;

public class RequestAddImagesValidator : AbstractValidator<RequestAddImagesJson>
{
    public const int URL_MAX_LENGTH = 500;

    public RequestAddImagesValidator()
    {
        RuleFor(request => request.ImageUrls)
            .NotEmpty().WithMessage(ResourceMessagesException.IMAGES_REQUIRED);

        RuleForEach(request => request.ImageUrls)
            .Must(ImageUrlRules.IsValid).WithMessage(ResourceMessagesException.PRODUCT_IMAGE_URL_INVALID)
            .MaximumLength(URL_MAX_LENGTH).WithMessage(ResourceMessagesException.IMAGE_URL_MAX_LENGTH);
    }
}
