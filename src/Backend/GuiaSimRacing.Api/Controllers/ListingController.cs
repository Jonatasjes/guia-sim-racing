using Asp.Versioning;
using GuiaSimRacing.Api.Security;
using GuiaSimRacing.Application.UseCases.Listings.AddPrice;
using GuiaSimRacing.Application.UseCases.Listings.ConfirmPrice;
using GuiaSimRacing.Application.UseCases.Listings.DeletePrice;
using GuiaSimRacing.Application.UseCases.Listings.GetActive;
using GuiaSimRacing.Application.UseCases.Listings.RegisterError;
using GuiaSimRacing.Application.UseCases.Listings.Update;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/listings")]
[ApiController]
public class ListingController : ControllerBase
{
    /// <summary>
    /// Lista os anúncios ativos de todas as lojas ativas (uso da coleta automática).
    /// </summary>
    [HttpGet]
    [Authorize(AuthPolicies.PRICE_COLLECTION)]
    [ProducesResponseType(typeof(List<ResponseListingJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActive([FromServices] IGetActiveListingsUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }

    /// <summary>
    /// Substitui os dados do anúncio. O produto e o histórico de preços não mudam.
    /// </summary>
    /// <remarks>
    /// Não há exclusão: com isActive false, o anúncio sai do melhor preço e da média, e o histórico
    /// continua guardado.
    /// </remarks>
    /// <param name="id">Id do anúncio.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateListingUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestListingJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Acrescenta um preço ao histórico do anúncio.
    /// </summary>
    /// <remarks>
    /// Vale para o lançamento à mão e para a coleta automática. O preço atual é o de collectedAt mais
    /// recente, então dá para lançar preços antigos sem mudar o atual. Em marketplace, soldBy é obrigatório;
    /// em loja própria, é ignorado.
    /// </remarks>
    /// <param name="id">Id do anúncio.</param>
    [HttpPost("{id:guid}/prices")]
    [Authorize(AuthPolicies.PRICE_COLLECTION)]
    [ProducesResponseType(typeof(ResponsePriceJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddPrice(
        [FromServices] IAddListingPriceUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestPriceJson request)
    {
        var result = await useCase.Execute(id, request);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Apaga um preço lançado errado.
    /// </summary>
    /// <remarks>
    /// Se for o preço atual do anúncio, o anterior mais recente volta a valer.
    /// </remarks>
    /// <param name="id">Id do anúncio.</param>
    /// <param name="priceId">Id do preço.</param>
    [HttpDelete("{id:guid}/prices/{priceId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePrice(
        [FromServices] IDeleteListingPriceUseCase useCase,
        [FromRoute] Guid id,
        [FromRoute] Guid priceId)
    {
        await useCase.Execute(id, priceId);

        return NoContent();
    }

    /// <summary>
    /// Confirma que o preço atual do anúncio está certo, para ele deixar de ser suspeito.
    /// </summary>
    /// <remarks>
    /// O preço passa a contar no melhor preço e na média. A confirmação continua valendo nas próximas
    /// coletas enquanto o preço e o vendedor forem os mesmos.
    /// </remarks>
    /// <param name="id">Id do anúncio.</param>
    [HttpPost("{id:guid}/confirm-price")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmPrice(
        [FromServices] IConfirmListingPriceUseCase useCase,
        [FromRoute] Guid id)
    {
        await useCase.Execute(id);

        return NoContent();
    }

    /// <summary>
    /// Registra que a coleta do anúncio falhou (uso da coleta automática).
    /// </summary>
    /// <remarks>
    /// O anúncio fica desatualizado até receber um novo preço.
    /// </remarks>
    /// <param name="id">Id do anúncio.</param>
    [HttpPost("{id:guid}/collection-errors")]
    [Authorize(AuthPolicies.PRICE_COLLECTION)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegisterCollectionError(
        [FromServices] IRegisterCollectionErrorUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestCollectionErrorJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }
}
