using GuiaSimRacing.Application.UseCases.Auth;
using GuiaSimRacing.Application.UseCases.Auth.ChangePassword;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Shouldly;

namespace Validators.Tests.Auth;

public class ChangePasswordUseCaseTests
{
    private const string NEW_PASSWORD = "uma senha nova";

    private readonly FakeUsers _users = new();

    [Fact]
    public async Task ReplacesTheTemporaryPassword()
    {
        var response = await Change(FakeUsers.PASSWORD, NEW_PASSWORD);

        response.MustChangePassword.ShouldBeFalse();
        response.AccessToken.ShouldBe("admin");
        _users.User.PasswordHash.ShouldBe("hash:" + NEW_PASSWORD);
        _users.User.MustChangePassword.ShouldBeFalse();
        _users.Commits.ShouldBe(1);
    }

    [Fact]
    public async Task WrongCurrentPasswordCountsAsAnAttempt()
    {
        await Should.ThrowAsync<ErrorOnValidationException>(() => Change("errada", NEW_PASSWORD));

        _users.User.FailedLoginAttempts.ShouldBe(1);
        _users.User.MustChangePassword.ShouldBeTrue();
        _users.Commits.ShouldBe(0);
    }

    [Fact]
    public async Task UserThatNoLongerExists()
    {
        await Should.ThrowAsync<InvalidLoginException>(() => Change(FakeUsers.PASSWORD, NEW_PASSWORD, Guid.NewGuid()));
    }

    [Theory]
    [InlineData("atual", "123456789012", true)]
    [InlineData("atual", "12345678901", false)]
    [InlineData("atual", "            ", false)]
    [InlineData("atual", null, false)]
    [InlineData("", "123456789012", false)]
    [InlineData("123456789012", "123456789012", false)]
    public void Validation(string current, string? newPassword, bool isValid)
    {
        var request = new RequestChangePasswordJson { CurrentPassword = current, NewPassword = newPassword! };

        new RequestChangePasswordValidator().Validate(request).IsValid.ShouldBe(isValid);
    }

    [Theory]
    [InlineData('a', 72, true)]
    [InlineData('a', 73, false)]
    [InlineData('ç', 36, true)]
    [InlineData('ç', 37, false)]
    public void MaximumLengthIsInBytes(char character, int count, bool isValid)
    {
        var request = new RequestChangePasswordJson { CurrentPassword = "atual", NewPassword = new string(character, count) };

        new RequestChangePasswordValidator().Validate(request).IsValid.ShouldBe(isValid);
    }

    private Task<ResponseAccessTokenJson> Change(string current, string newPassword, Guid? userId = null) =>
        new ChangePasswordUseCase(_users, new CredentialVerifier(_users, _users), _users, _users, _users)
            .Execute(userId ?? _users.User.Id, new RequestChangePasswordJson { CurrentPassword = current, NewPassword = newPassword });
}
