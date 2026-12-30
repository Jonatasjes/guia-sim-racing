using FluentValidation;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Setups;

public class RequestSetupValidator : AbstractValidator<RequestSetupJson>
{
    public const int TITLE_MAX_LENGTH = 200;
    public const int SUMMARY_MAX_LENGTH = 500;

    public const int NOTE_MAX_LENGTH = 200;

    /// <summary>Folga grande para um texto longo com marcação HTML.</summary>
    public const int CONTENT_MAX_LENGTH = 100_000;

    public RequestSetupValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty().WithMessage(ResourceMessagesException.SETUP_TITLE_REQUIRED)
            .MaximumLength(TITLE_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.SETUP_TITLE_MAX_LENGTH, TITLE_MAX_LENGTH));

        When(request => string.IsNullOrWhiteSpace(request.Slug) == false, () =>
        {
            RuleFor(request => request.Slug)
                .Must(slug => Slug.IsValid(slug!.Trim())).WithMessage(ResourceMessagesException.SETUP_SLUG_INVALID)
                .MaximumLength(Slug.MAX_LENGTH)
                .WithMessage(string.Format(ResourceMessagesException.SETUP_SLUG_MAX_LENGTH, Slug.MAX_LENGTH));
        });

        RuleFor(request => request.Summary)
            .MaximumLength(SUMMARY_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.SETUP_SUMMARY_MAX_LENGTH, SUMMARY_MAX_LENGTH));

        RuleFor(request => request.Content)
            .MaximumLength(CONTENT_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.SETUP_CONTENT_MAX_LENGTH, CONTENT_MAX_LENGTH));

        RuleFor(request => request.Status)
            .IsInEnum().WithMessage(ResourceMessagesException.SETUP_STATUS_INVALID);

        RuleForEach(request => request.Platforms)
            .IsInEnum().WithMessage(ResourceMessagesException.SETUP_PLATFORM_INVALID);

        RuleFor(request => request.Platforms)
            .NotEmpty().WithMessage(ResourceMessagesException.SETUP_PLATFORMS_REQUIRED)
            .When(request => request.Status == SetupStatus.Published);

        RuleFor(request => request.ProductIds)
            .NotEmpty().WithMessage(ResourceMessagesException.SETUP_PRODUCTS_REQUIRED);

        // Vale para as duas listas juntas: um produto é do setup ou é opcional.
        RuleFor(request => request)
            .Must(request =>
            {
                var ids = request.ProductIds.Concat(request.Options.Select(option => option.ProductId)).ToList();

                return ids.Distinct().Count() == ids.Count;
            })
            .WithMessage(ResourceMessagesException.SETUP_PRODUCTS_DUPLICATED);

        RuleForEach(request => request.Options)
            .Must(option => (option.Note?.Trim().Length ?? 0) <= NOTE_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.SETUP_NOTE_MAX_LENGTH, NOTE_MAX_LENGTH));
    }
}
