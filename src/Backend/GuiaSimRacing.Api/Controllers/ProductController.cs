using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.Patch;
using GuiaSimRacing.Application.UseCases.Products.Register;
using GuiaSimRacing.Application.UseCases.Products.Update;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[ApiController]
public class ProductController : ControllerBase
{
    /// <summary>
    /// Busca um produto pelo id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseProductJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetProductByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }

    /// <summary>
    /// Cadastra um novo produto.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredProductJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] IRegisterProductUseCase useCase,
        [FromBody] RequestProductJson request)
    {
        var result = await useCase.Execute(request);

        var version = RouteData.Values["version"]?.ToString() ?? "1.0";

        return CreatedAtAction(nameof(GetById), new { version, id = result.Id }, result);
    }

    /// <summary>
    /// Substitui todos os dados do produto. Campos opcionais não enviados ficam vazios
    /// e categoryIds não enviado remove todas as categorias.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateProductUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestProductJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Altera só os campos enviados. Campo ausente ou null mantém o valor atual;
    /// string vazia em brand, model, reviewContent ou youtubeUrl limpa o campo;
    /// categoryIds vazio remove todas as categorias.
    /// </summary>
    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(
        [FromServices] IPatchProductUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestPatchProductJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }
}
