using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Auth.Login;

public class RequestLoginValidator : AbstractValidator<RequestLoginJson>
{
    public RequestLoginValidator()
    {
        RuleFor(request => request.Email).NotEmpty().WithMessage(ResourceMessagesException.LOGIN_EMAIL_REQUIRED);
        RuleFor(request => request.Password).NotEmpty().WithMessage(ResourceMessagesException.LOGIN_PASSWORD_REQUIRED);
    }
}
