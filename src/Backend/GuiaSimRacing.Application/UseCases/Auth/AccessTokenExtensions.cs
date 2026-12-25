using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Security;

namespace GuiaSimRacing.Application.UseCases.Auth;

internal static class AccessTokenExtensions
{
    public static ResponseAccessTokenJson GenerateResponse(this IAccessTokenGenerator generator, User user)
    {
        var token = generator.Generate(user);

        return new ResponseAccessTokenJson
        {
            AccessToken = token.Value,
            ExpiresAt = token.ExpiresAt,
            MustChangePassword = user.MustChangePassword
        };
    }
}
