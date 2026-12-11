using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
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
    /// Lista todos os produtos em ordem alfabética, de forma paginada.
    /// </summary>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromServices] IFilterProductsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, null);

        return Ok(result);
    }

    /// <summary>
    /// Filtra os produtos, em ordem alfabética e de forma paginada.
    /// Filtros não enviados (ou listas vazias) não restringem o resultado.
    /// </summary>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpPost("filter")]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Filter(
        [FromServices] IFilterProductsUseCase useCase,
        [FromBody] RequestFilterProductJson? filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, filter);

        return Ok(result);
    }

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
    /// string vazia em brand, model, reviewContent, youtubeUrl ou imageUrl limpa o campo;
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

    /// <summary>
    /// Exclui o produto. Os vínculos com categorias são removidos junto;
    /// as categorias continuam existindo.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromServices] IDeleteProductUseCase useCase,
        [FromRoute] Guid id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
