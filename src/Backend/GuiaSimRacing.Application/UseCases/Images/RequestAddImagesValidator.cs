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
            .Must(BeAValidHttpUrl).WithMessage(ResourceMessagesException.PRODUCT_IMAGE_URL_INVALID)
            .MaximumLength(URL_MAX_LENGTH).WithMessage(ResourceMessagesException.IMAGE_URL_MAX_LENGTH);
    }

    private static bool BeAValidHttpUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
