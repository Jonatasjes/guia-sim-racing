using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Components.AddImages;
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
