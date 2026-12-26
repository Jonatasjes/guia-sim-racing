using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Reviews.GetPaginated;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reviews")]
[ApiController]
public class ReviewController : ControllerBase
{
    /// <summary>
    /// Lista os reviews para o site, do mais novo para o mais antigo.
    /// </summary>
    /// <remarks>
    /// Só entram produtos ativados, mesmo com login. O texto completo vem na busca do produto. A paginação segue
    /// as mesmas regras da listagem de produtos.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de reviews por página (máximo 100).</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductReviewJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IGetPaginatedReviewsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize);

        return Ok(result);
    }
}
