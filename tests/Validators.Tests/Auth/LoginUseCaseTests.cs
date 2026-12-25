using GuiaSimRacing.Application.UseCases.Auth;
using GuiaSimRacing.Application.UseCases.Auth.Login;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Shouldly;

namespace Validators.Tests.Auth;

public class LoginUseCaseTests
{
    private readonly FakeUsers _users = new();

    [Fact]
    public async Task TemporaryPasswordOnlyAllowsChangingIt()
    {
        var response = await Login(" ADMIN@guia.com ", FakeUsers.PASSWORD);

        response.MustChangePassword.ShouldBeTrue();
        response.AccessToken.ShouldBe("password-change");
    }

    [Fact]
    public async Task DefinitivePasswordGivesAccessToTheAdmin()
    {
        _users.User.MustChangePassword = false;

        var response = await Login(_users.User.Email, FakeUsers.PASSWORD);

        response.MustChangePassword.ShouldBeFalse();
        response.AccessToken.ShouldBe("admin");
    }

    [Theory]
    [InlineData("admin@guia.com", "errada")]
    [InlineData("outro@guia.com", FakeUsers.PASSWORD)]
    public async Task WrongCredentials(string email, string password)
    {
        await Should.ThrowAsync<InvalidLoginException>(() => Login(email, password));
    }

    [Theory]
    [InlineData("", "senha")]
    [InlineData("admin@guia.com", "")]
    [InlineData(null, null)]
    public async Task EmptyFields(string? email, string? password)
    {
        await Should.ThrowAsync<ErrorOnValidationException>(() => Login(email!, password!));
    }

    [Fact]
    public async Task LockedUserIsRefusedEvenWithTheRightPassword()
    {
        for (var attempt = 0; attempt < User.FREE_ATTEMPTS; attempt++)
            await Should.ThrowAsync<InvalidLoginException>(() => Login(_users.User.Email, "errada"));

        await Should.ThrowAsync<InvalidLoginException>(() => Login(_users.User.Email, FakeUsers.PASSWORD));

        // Tentar durante o bloqueio não aumenta o bloqueio.
        _users.User.FailedLoginAttempts.ShouldBe(User.FREE_ATTEMPTS);

        _users.User.LockedUntil = DateTime.UtcNow.AddSeconds(-1);

        await Login(_users.User.Email, FakeUsers.PASSWORD);

        _users.User.FailedLoginAttempts.ShouldBe(0);
        _users.User.LockedUntil.ShouldBeNull();
    }

    [Fact]
    public async Task AttemptThatWasNotCountedIsRefused()
    {
        _users.LosesRace = true;

        await Should.ThrowAsync<InvalidLoginException>(() => Login(_users.User.Email, FakeUsers.PASSWORD));
    }

    private Task<ResponseAccessTokenJson> Login(string email, string password) =>
        new LoginUseCase(_users, new CredentialVerifier(_users, _users), _users)
            .Execute(new RequestLoginJson { Email = email, Password = password });
}
