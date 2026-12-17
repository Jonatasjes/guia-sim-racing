using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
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
        [FromServices] IFilterProductsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, null);

        return Ok(result);
    }

    /// <summary>
    /// Filtra os produtos, em ordem alfabética e de forma paginada.
    /// </summary>
    /// <remarks>
    /// Filtros não enviados (ou listas vazias) não restringem o resultado. Filtros diferentes
    /// se somam (E); dentro de uma lista, vale qualquer valor (OU). A paginação segue as mesmas
    /// regras da listagem. Se compatibleWithProductId não existir, a resposta é 404.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpPost("filter")]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductSummaryJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Filter(
        [FromServices] IFilterProductsUseCase useCase,
        [FromBody] RequestFilterProductJson filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, filter);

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

    /// <summary>
    /// Exclui o produto.
    /// </summary>
    /// <remarks>
    /// Remove o produto e a ligação dele com os componentes. Os componentes e as compatibilidades
    /// continuam existindo, porque podem fazer parte de outros produtos. Se o produto ainda estiver
    /// na planilha do catálogo, a próxima importação cria ele de novo.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpDelete("{id:guid}")]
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
