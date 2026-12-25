using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using System.Text;

namespace GuiaSimRacing.Application.UseCases.Auth.ChangePassword;

public class RequestChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
{
    public const int MIN_LENGTH = 12;

    /// <summary>O BCrypt ignora o que passa disso.</summary>
    public const int MAX_BYTES = 72;

    public RequestChangePasswordValidator()
    {
        RuleFor(request => request.CurrentPassword)
            .NotEmpty().WithMessage(ResourceMessagesException.CURRENT_PASSWORD_REQUIRED);

        RuleFor(request => request.NewPassword)
            .Cascade(CascadeMode.Stop)
            .Must(password => string.IsNullOrWhiteSpace(password) == false && password.Length >= MIN_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.NEW_PASSWORD_MIN_LENGTH, MIN_LENGTH))
            .Must(password => Encoding.UTF8.GetByteCount(password) <= MAX_BYTES)
            .WithMessage(string.Format(ResourceMessagesException.NEW_PASSWORD_MAX_BYTES, MAX_BYTES))
            .NotEqual(request => request.CurrentPassword)
            .WithMessage(ResourceMessagesException.NEW_PASSWORD_SAME_AS_CURRENT);
    }
}
