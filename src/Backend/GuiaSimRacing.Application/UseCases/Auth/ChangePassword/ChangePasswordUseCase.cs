using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.User;
using GuiaSimRacing.Domain.Security;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Auth.ChangePassword;

/// <summary>Troca a senha do usuário logado e devolve um token novo, já com acesso ao admin.</summary>
public class ChangePasswordUseCase : IChangePasswordUseCase
{
    private readonly IUserUpdateOnlyRepository _repository;
    private readonly CredentialVerifier _credentialVerifier;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenGenerator _tokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public ChangePasswordUseCase(
        IUserUpdateOnlyRepository repository,
        CredentialVerifier credentialVerifier,
        IPasswordHasher passwordHasher,
        IAccessTokenGenerator tokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _credentialVerifier = credentialVerifier;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseAccessTokenJson> Execute(Guid userId, RequestChangePasswordJson request)
    {
        var result = new RequestChangePasswordValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        // O usuário pode ter sido apagado do banco com o token ainda válido.
        var user = await _repository.GetById(userId)
            ?? throw new InvalidLoginException();

        // 400, e não 401: a sessão continua válida, só a senha digitada está errada.
        if (await _credentialVerifier.IsValid(user, request.CurrentPassword) == false)
            throw new ErrorOnValidationException([ResourceMessagesException.CURRENT_PASSWORD_INVALID]);

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.MustChangePassword = false;

        await _unitOfWork.Commit();

        return _tokenGenerator.GenerateResponse(user);
    }
}
