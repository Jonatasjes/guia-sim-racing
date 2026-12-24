using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Prices.GetPaginated;
using GuiaSimRacing.Application.UseCases.Prices.GetSummary;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/prices")]
[ApiController]
public class PriceController : ControllerBase
{
    /// <summary>
    /// Totais de preços para os cartões do admin.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ResponsePriceSummaryJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromServices] IGetPriceSummaryUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }

    /// <summary>
    /// Lista os produtos em ordem alfabética, com melhor preço, média e avisos.
    /// </summary>
    /// <remarks>
    /// Traz também os produtos sem anúncio. Filtros diferentes se somam (E), e a paginação segue as
    /// mesmas regras da listagem de produtos.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductPricingJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IGetPaginatedPricesUseCase useCase,
        [FromQuery] RequestFilterPricesJson filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, filter);

        return Ok(result);
    }
}
