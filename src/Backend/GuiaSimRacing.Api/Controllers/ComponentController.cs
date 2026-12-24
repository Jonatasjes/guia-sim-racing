using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Components.AddImages;
using GuiaSimRacing.Application.UseCases.Components.Filter;
using GuiaSimRacing.Application.UseCases.Components.GetById;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/components")]
[ApiController]
public class ComponentController : ControllerBase
{
    /// <summary>
    /// Lista os componentes (as peças: bases, volantes, pedais...) de forma paginada, por tipo,
    /// marca e modelo.
    /// </summary>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de componentes por página (máximo 100).</param>
    /// <param name="search">Trecho do SKU, da marca, do modelo ou da série.</param>
    /// <param name="componentType">Só componentes desse tipo.</param>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseComponentSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IFilterComponentsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] ComponentType? componentType = null)
    {
        var result = await useCase.Execute(page, pageSize, search, componentType);

        return Ok(result);
    }

    /// <summary>
    /// O componente com a ficha do tipo, as imagens, as compatibilidades em que aparece e os
    /// produtos (avulsos e kits) que o contêm.
    /// </summary>
    /// <param name="id">Id do componente.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResponseComponentDetailJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetComponentByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }

    /// <summary>
    /// Adiciona imagens ao componente (a peça: base, volante, pedal...).
    /// </summary>
    /// <remarks>
    /// As imagens entram no fim da lista, na ordem enviada; a primeira é a principal. Links que o
    /// componente já tem são ignorados, e o limite é de 20 imagens. Todo produto que contém o
    /// componente e não tem imagem própria passa a usar essas imagens. Se a aba do componente
    /// na planilha tiver a coluna ImageUrls, a próxima importação substitui a lista pela da planilha.
    /// </remarks>
    /// <param name="id">Id do componente.</param>
    [HttpPost("{id:guid}/images")]
    [ProducesResponseType(typeof(ResponseImagesJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddImages(
        [FromServices] IAddComponentImagesUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestAddImagesJson request)
    {
        var result = await useCase.Execute(id, request);

        return Ok(result);
    }
}
