using GuiaSimRacing.Domain.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GuiaSimRacing.Api.Security;

public static class AuthenticationExtension
{
    public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = JwtSettings.Load(configuration);
        var collectionKey = configuration[CollectionKeyHandler.SETTING] ?? string.Empty;

        if (collectionKey.Length > 0 && Encoding.UTF8.GetByteCount(collectionKey) < CollectionKeyHandler.MIN_KEY_BYTES)
            throw new InvalidOperationException(
                $"{CollectionKeyHandler.SETTING} precisa ter pelo menos {CollectionKeyHandler.MIN_KEY_BYTES} caracteres aleatórios.");

        services.AddSingleton(settings);
        services.AddSingleton<IAccessTokenGenerator, JwtTokenGenerator>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            // Mantém os nomes originais das claims (sub, scope).
            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = JwtSettings.ISSUER,
                ValidAudience = JwtSettings.AUDIENCE,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        })
        .AddScheme<CollectionKeyOptions, CollectionKeyHandler>(CollectionKeyHandler.SCHEME, options => options.ApiKey = collectionKey);

        var adminOnly = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireClaim(AuthPolicies.SCOPE_CLAIM, AuthPolicies.ADMIN_SCOPE)
            .Build();

        services.AddAuthorizationBuilder()
            .SetDefaultPolicy(adminOnly)
            // Vale para o que não tem marcação nenhuma: um endpoint novo nasce fechado.
            .SetFallbackPolicy(adminOnly)
            .AddPolicy(AuthPolicies.PASSWORD_CHANGE, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(AuthPolicies.SCOPE_CLAIM, AuthPolicies.ADMIN_SCOPE, AuthPolicies.PASSWORD_CHANGE_SCOPE))
            .AddPolicy(AuthPolicies.PRICE_COLLECTION, policy => policy
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, CollectionKeyHandler.SCHEME)
                .RequireAuthenticatedUser()
                .RequireClaim(AuthPolicies.SCOPE_CLAIM, AuthPolicies.ADMIN_SCOPE, AuthPolicies.PRICE_COLLECTION_SCOPE));
    }
}
