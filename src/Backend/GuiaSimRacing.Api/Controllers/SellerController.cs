using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Sellers.Create;
using GuiaSimRacing.Application.UseCases.Sellers.GetAll;
using GuiaSimRacing.Application.UseCases.Sellers.Update;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sellers")]
[ApiController]
public class SellerController : ControllerBase
{
    /// <summary>
    /// Lista todas as lojas em ordem alfabética, com a situação da coleta de cada uma.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseSellerJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllSellersUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }

    /// <summary>
    /// Cadastra uma loja. O nome não pode repetir, nem mudando só maiúsculas.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseSellerJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateSellerUseCase useCase,
        [FromBody] RequestSellerJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Substitui os dados da loja.
    /// </summary>
    /// <remarks>
    /// Não há exclusão: com isActive false, os anúncios da loja saem do melhor preço e da média, e o
    /// histórico continua guardado.
    /// </remarks>
    /// <param name="id">Id da loja.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateSellerUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestSellerJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }
}
