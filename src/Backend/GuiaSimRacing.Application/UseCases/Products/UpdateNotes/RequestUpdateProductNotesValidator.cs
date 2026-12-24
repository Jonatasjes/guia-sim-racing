using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateNotes;

public class RequestUpdateProductNotesValidator : AbstractValidator<RequestUpdateProductNotesJson>
{
    public const int NOTES_MAX_LENGTH = 10_000;

    public RequestUpdateProductNotesValidator()
    {
        RuleFor(request => request.Notes)
            .MaximumLength(NOTES_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.PRODUCT_NOTES_MAX_LENGTH, NOTES_MAX_LENGTH));
    }
}
