using Asp.Versioning;
using GuiaSimRacing.Api.Security;
using GuiaSimRacing.Application.UseCases.Comparisons.Create;
using GuiaSimRacing.Application.UseCases.Comparisons.Delete;
using GuiaSimRacing.Application.UseCases.Comparisons.GetById;
using GuiaSimRacing.Application.UseCases.Comparisons.GetBySlug;
using GuiaSimRacing.Application.UseCases.Comparisons.GetPaginated;
using GuiaSimRacing.Application.UseCases.Comparisons.Update;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/comparisons")]
[ApiController]
public class ComparisonController : ControllerBase
{
    /// <summary>
    /// Lista as comparações, da alterada mais recentemente para a mais antiga.
    /// </summary>
    /// <remarks>
    /// No admin, inclui rascunhos e pendentes (isPending). Sem login, só vêm as que o site mostra. A paginação segue as mesmas regras da listagem de produtos.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de comparações por página (máximo 100).</param>
    /// <param name="productId">Só as comparações que têm esse produto.</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseComparisonSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IGetPaginatedComparisonsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? productId = null)
    {
        var result = await useCase.Execute(page, pageSize, productId, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Busca uma comparação pelo id para edição no admin, publicada ou não.
    /// </summary>
    /// <param name="id">Id da comparação.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResponseComparisonJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetComparisonByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }

    /// <summary>
    /// Busca uma comparação pelo slug para a página dela no site, com a ficha de cada produto.
    /// </summary>
    /// <remarks>
    /// Rascunhos e comparações pendentes (menos de 2 produtos ativos ou tipos diferentes) respondem 404. Produtos
    /// desativados ficam de fora.
    /// </remarks>
    /// <param name="slug">Endereço da comparação (ex.: r5-vs-r9).</param>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseComparisonPageJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(
        [FromServices] IGetComparisonBySlugUseCase useCase,
        [FromRoute] string slug)
    {
        var result = await useCase.Execute(slug);

        return Ok(result);
    }

    /// <summary>
    /// Cria uma comparação entre dois ou mais produtos do mesmo tipo.
    /// </summary>
    /// <remarks>
    /// A ordem de productIds é a ordem de exibição. Sem slug, ele é gerado a partir do título. O texto
    /// (content) só é obrigatório para publicar.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseComparisonJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateComparisonUseCase useCase,
        [FromBody] RequestComparisonJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Substitui todos os dados da comparação, incluindo a lista de produtos.
    /// </summary>
    /// <remarks>
    /// Campos opcionais não enviados ficam vazios, e sem status a comparação volta a ser rascunho. A
    /// exceção é o slug: sem ele, o atual é mantido, para não quebrar links já divulgados.
    /// </remarks>
    /// <param name="id">Id da comparação.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateComparisonUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestComparisonJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Exclui a comparação. Os produtos continuam existindo.
    /// </summary>
    /// <param name="id">Id da comparação.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromServices] IDeleteComparisonUseCase useCase,
        [FromRoute] Guid id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
