using Asp.Versioning;
using GuiaSimRacing.Api.Security;
using GuiaSimRacing.Application.UseCases.Setups.Create;
using GuiaSimRacing.Application.UseCases.Setups.Delete;
using GuiaSimRacing.Application.UseCases.Setups.GetAll;
using GuiaSimRacing.Application.UseCases.Setups.GetById;
using GuiaSimRacing.Application.UseCases.Setups.GetBySlug;
using GuiaSimRacing.Application.UseCases.Setups.Update;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/setups")]
[ApiController]
public class SetupController : ControllerBase
{
    /// <summary>
    /// Lista todos os setups prontos, do alterado mais recentemente para o mais antigo, com o preço atual.
    /// </summary>
    /// <remarks>
    /// Sem paginação: são poucos, escolhidos à mão. No admin, inclui rascunhos e pendentes (isPending), com os
    /// avisos (issues). Sem login, só vêm os que o site mostra.
    /// </remarks>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ResponseSetupSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllSetupsUseCase useCase)
    {
        var result = await useCase.Execute(onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Busca um setup pelo id para edição no admin, publicado ou não.
    /// </summary>
    /// <param name="id">Id do setup.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResponseSetupJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromServices] IGetSetupByIdUseCase useCase, [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }

    /// <summary>
    /// Busca um setup pelo slug para a página dele no site.
    /// </summary>
    /// <remarks>Rascunhos e pendentes (com produto excluído ou desativado) respondem 404.</remarks>
    /// <param name="slug">Endereço do setup (ex.: primeiro-direct-drive).</param>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseSetupJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug([FromServices] IGetSetupBySlugUseCase useCase, [FromRoute] string slug)
    {
        var result = await useCase.Execute(slug);

        return Ok(result);
    }

    /// <summary>
    /// Cria um setup.
    /// </summary>
    /// <remarks>
    /// A ordem de productIds é a ordem de exibição. Os opcionais (options) não entram no total. Sem slug, ele é gerado a partir do título. A plataforma só é
    /// obrigatória para publicar. Os avisos (issues) não impedem de salvar nem de publicar.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseSetupJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromServices] ICreateSetupUseCase useCase, [FromBody] RequestSetupJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Substitui todos os dados do setup, incluindo as listas de produtos e de opcionais.
    /// </summary>
    /// <remarks>
    /// Campos opcionais não enviados ficam vazios, e sem status o setup volta a ser rascunho. A exceção é o
    /// slug: sem ele, o atual é mantido, para não quebrar links já divulgados.
    /// </remarks>
    /// <param name="id">Id do setup.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ResponseSetupJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateSetupUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestSetupJson request)
    {
        var result = await useCase.Execute(id, request);

        return Ok(result);
    }

    /// <summary>
    /// Exclui o setup. Os produtos continuam existindo.
    /// </summary>
    /// <param name="id">Id do setup.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromServices] IDeleteSetupUseCase useCase, [FromRoute] Guid id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
