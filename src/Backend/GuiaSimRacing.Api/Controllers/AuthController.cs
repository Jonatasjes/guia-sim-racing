using Asp.Versioning;
using GuiaSimRacing.Api.Security;
using GuiaSimRacing.Application.UseCases.Auth.ChangePassword;
using GuiaSimRacing.Application.UseCases.Auth.Login;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    /// <summary>
    /// Entra com e-mail e senha e devolve o token de acesso.
    /// </summary>
    /// <remarks>
    /// Com mustChangePassword true, a senha é temporária e o token só serve para PUT /auth/password.
    /// A partir de 5 senhas erradas seguidas, o acesso fica bloqueado por 1 minuto, e o tempo dobra a
    /// cada nova falha, até 15 minutos. A resposta é a mesma para e-mail inexistente, senha errada e
    /// acesso bloqueado.
    /// </remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseAccessTokenJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromServices] ILoginUseCase useCase,
        [FromBody] RequestLoginJson request)
    {
        var result = await useCase.Execute(request);

        return Ok(result);
    }

    /// <summary>
    /// Confere se o token ainda dá acesso ao admin.
    /// </summary>
    /// <remarks>
    /// O front não tem o segredo que assina os tokens, então pergunta à API: 204 é acesso liberado, 401 é
    /// token inválido ou expirado, e 403 é token de senha temporária, que só serve para trocá-la.
    /// </remarks>
    [HttpGet("session")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult CheckSession() => NoContent();

    /// <summary>
    /// Troca a senha do usuário logado e devolve um token novo, com acesso ao admin.
    /// </summary>
    /// <remarks>
    /// Aceita também o token de quem entrou com senha temporária. Senha atual errada devolve 400 e conta
    /// como tentativa de login.
    /// </remarks>
    [HttpPut("password")]
    [Authorize(AuthPolicies.PASSWORD_CHANGE)]
    [ProducesResponseType(typeof(ResponseAccessTokenJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        [FromServices] IChangePasswordUseCase useCase,
        [FromBody] RequestChangePasswordJson request)
    {
        var userId = Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

        var result = await useCase.Execute(userId, request);

        return Ok(result);
    }
}
