using FluentValidation;
using GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Comparisons;

public class RequestComparisonValidator : AbstractValidator<RequestComparisonJson>
{
    public const int TITLE_MAX_LENGTH = 200;
    public const int SUMMARY_MAX_LENGTH = 500;

    /// <summary>Folga grande para um texto longo com marcação HTML.</summary>
    public const int CONTENT_MAX_LENGTH = 100_000;

    public RequestComparisonValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty().WithMessage(ResourceMessagesException.COMPARISON_TITLE_REQUIRED)
            .MaximumLength(TITLE_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.COMPARISON_TITLE_MAX_LENGTH, TITLE_MAX_LENGTH));

        When(request => string.IsNullOrWhiteSpace(request.Slug) == false, () =>
        {
            RuleFor(request => request.Slug)
                .Must(slug => Slug.IsValid(slug!.Trim())).WithMessage(ResourceMessagesException.COMPARISON_SLUG_INVALID)
                .MaximumLength(Slug.MAX_LENGTH)
                .WithMessage(string.Format(ResourceMessagesException.COMPARISON_SLUG_MAX_LENGTH, Slug.MAX_LENGTH));
        });

        RuleFor(request => request.Summary)
            .MaximumLength(SUMMARY_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.COMPARISON_SUMMARY_MAX_LENGTH, SUMMARY_MAX_LENGTH));

        RuleFor(request => request.Content)
            .MaximumLength(CONTENT_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.COMPARISON_CONTENT_MAX_LENGTH, CONTENT_MAX_LENGTH));

        RuleFor(request => request.Content)
            .NotEmpty().WithMessage(ResourceMessagesException.COMPARISON_CONTENT_REQUIRED)
            .When(request => request.Status == ComparisonStatus.Published);

        // Vídeo opcional, com as mesmas regras do vídeo de review do produto.
        When(request => string.IsNullOrWhiteSpace(request.YoutubeUrl) == false, () =>
        {
            RuleFor(request => request.YoutubeUrl)
                .Must(url => url!.Trim().Length <= RequestUpdateYoutubeUrlValidator.URL_MAX_LENGTH)
                .WithMessage(ResourceMessagesException.YOUTUBE_URL_MAX_LENGTH)
                .Must(url => RequestUpdateYoutubeUrlValidator.IsYoutubeUrl(url!.Trim()))
                .WithMessage(ResourceMessagesException.YOUTUBE_URL_INVALID);
        });

        RuleFor(request => request.Status)
            .IsInEnum().WithMessage(ResourceMessagesException.COMPARISON_STATUS_INVALID);

        RuleFor(request => request.ProductIds)
            .Must(ids => ids.Count >= Comparison.MIN_PRODUCTS)
            .WithMessage(string.Format(ResourceMessagesException.COMPARISON_PRODUCTS_MIN, Comparison.MIN_PRODUCTS))
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage(ResourceMessagesException.COMPARISON_PRODUCTS_DUPLICATED);
    }
}
