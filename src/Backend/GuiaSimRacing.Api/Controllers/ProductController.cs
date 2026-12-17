using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.GetPaginated;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[ApiController]
public class ProductController : ControllerBase
{
    /// <summary>
    /// Lista os produtos em ordem alfabética, de forma paginada.
    /// </summary>
    /// <remarks>
    /// Valores fora do intervalo não geram erro: página menor que 1 vira 1, quantidade menor
    /// que 1 vira 10 e quantidade acima de 100 vira 100. A resposta informa a página e a
    /// quantidade usadas, além do total de produtos.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductSummaryJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IGetPaginatedProductsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize);

        return Ok(result);
    }

    /// <summary>
    /// Busca um produto pelo id, com tudo o que se relaciona a ele.
    /// </summary>
    /// <remarks>
    /// Traz os dados do produto, os componentes que vêm nele (cada um com os detalhes do seu
    /// tipo: base, volante, pedal, câmbio, freio de mão ou acessório) e as compatibilidades
    /// de cada componente.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResponseProductJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetProductByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }
}
