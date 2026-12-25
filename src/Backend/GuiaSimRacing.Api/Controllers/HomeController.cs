using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Home;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/home")]
[ApiController]
public class HomeController : ControllerBase
{
    /// <summary>
    /// Tudo o que a página inicial do site mostra, numa chamada só.
    /// </summary>
    /// <remarks>
    /// Traz os tipos e os níveis com algum produto, até 8 produtos com preço válido, 4 comparações e 6 reviews.
    /// Só entra o que um visitante pode ver, mesmo com login. Uma lista vazia quer dizer que a seção não tem
    /// conteúdo.
    /// </remarks>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseHomeJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromServices] IGetHomeUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }
}
