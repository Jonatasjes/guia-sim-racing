using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.User;
using GuiaSimRacing.Domain.Security;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Auth.Login;

/// <summary>
/// Troca e-mail e senha por um token. E-mail inexistente, senha errada e acesso bloqueado dão a mesma
/// resposta, para não revelar quais e-mails existem.
/// </summary>
public class LoginUseCase : ILoginUseCase
{
    private readonly IUserReadOnlyRepository _repository;
    private readonly CredentialVerifier _credentialVerifier;
    private readonly IAccessTokenGenerator _tokenGenerator;

    public LoginUseCase(
        IUserReadOnlyRepository repository,
        CredentialVerifier credentialVerifier,
        IAccessTokenGenerator tokenGenerator)
    {
        _repository = repository;
        _credentialVerifier = credentialVerifier;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<ResponseAccessTokenJson> Execute(RequestLoginJson request)
    {
        var result = new RequestLoginValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var user = await _repository.GetByEmail(request.Email.Trim());

        if (await _credentialVerifier.IsValid(user, request.Password) == false)
            throw new InvalidLoginException();

        return _tokenGenerator.GenerateResponse(user!);
    }
}
