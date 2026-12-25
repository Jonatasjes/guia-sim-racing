using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Security;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace GuiaSimRacing.Api.Security;

public class JwtTokenGenerator : IAccessTokenGenerator
{
    private readonly JwtSettings _settings;

    public JwtTokenGenerator(JwtSettings settings)
    {
        _settings = settings;
    }

    public AccessToken Generate(User user)
    {
        var minutes = user.MustChangePassword ? _settings.PasswordChangeExpirationMinutes : _settings.ExpirationMinutes;
        var expiresAt = DateTime.UtcNow.AddMinutes(minutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.ISSUER,
            Audience = JwtSettings.AUDIENCE,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(AuthPolicies.SCOPE_CLAIM, user.MustChangePassword ? AuthPolicies.PASSWORD_CHANGE_SCOPE : AuthPolicies.ADMIN_SCOPE)
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        });

        return new AccessToken(token, expiresAt);
    }
}
