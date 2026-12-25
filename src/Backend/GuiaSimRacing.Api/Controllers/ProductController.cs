using Asp.Versioning;
using GuiaSimRacing.Api.Security;
using GuiaSimRacing.Application.UseCases.Comparisons.GetByProduct;
using GuiaSimRacing.Application.UseCases.Listings.Create;
using GuiaSimRacing.Application.UseCases.Listings.Import;
using GuiaSimRacing.Application.UseCases.Prices.GetByProduct;
using GuiaSimRacing.Application.UseCases.Prices.GetHistory;
using GuiaSimRacing.Application.UseCases.Products.AddImages;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.UpdateActive;
using GuiaSimRacing.Application.UseCases.Products.UpdateNotes;
using GuiaSimRacing.Application.UseCases.Products.UpdateReview;
using GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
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
    /// quantidade usadas, além do total de produtos. Cada produto traz o melhor preço, se houver. Sem login,
    /// só vêm os produtos ativados.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductCardJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginated(
        [FromServices] IFilterProductsUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, null, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Filtra os produtos, em ordem alfabética e de forma paginada.
    /// </summary>
    /// <remarks>
    /// Filtros não enviados (ou listas vazias) não restringem o resultado. Filtros diferentes
    /// se somam (E); dentro de uma lista, vale qualquer valor (OU). A paginação segue as mesmas
    /// regras da listagem. Se compatibleWithProductId não existir, a resposta é 404.
    /// Sem login, só traz os produtos ativados, seja qual for o isActive enviado.
    /// </remarks>
    /// <param name="page">Página atual, começando em 1.</param>
    /// <param name="pageSize">Quantidade de produtos por página (máximo 100).</param>
    [HttpPost("filter")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseListPaginatedJson<ResponseProductCardJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Filter(
        [FromServices] IFilterProductsUseCase useCase,
        [FromBody] RequestFilterProductJson filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await useCase.Execute(page, pageSize, filter, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Busca um produto pelo id, com tudo o que se relaciona a ele.
    /// </summary>
    /// <remarks>
    /// Traz os dados do produto, os componentes que vêm nele (cada um com os detalhes do seu
    /// tipo: base, volante, pedal, câmbio, freio de mão ou acessório) e as compatibilidades
    /// de cada componente. Sem login, um produto desativado responde 404.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseProductJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetProductByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Busca um produto pelo slug, para a página dele no site. A resposta é a mesma da busca pelo id.
    /// </summary>
    /// <remarks>
    /// O slug é criado a partir do nome quando o produto entra no catálogo e não muda depois. Sem login, um
    /// produto desativado responde 404.
    /// </remarks>
    /// <param name="slug">Endereço do produto (ex.: base-moza-r5).</param>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseProductJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(
        [FromServices] IGetProductByIdUseCase useCase,
        [FromRoute] string slug)
    {
        var result = await useCase.Execute(slug, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Lista as comparações publicadas em que o produto aparece, para a página dele no site.
    /// </summary>
    /// <remarks>
    /// Da alterada mais recentemente para a mais antiga. Rascunhos e comparações pendentes (menos de
    /// 2 produtos ativos ou tipos diferentes) não entram, e um produto desativado responde 404. O texto completo vem na busca da comparação pelo slug.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpGet("{id:guid}/comparisons")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ResponseComparisonSummaryJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComparisons(
        [FromServices] IGetComparisonsByProductUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }

    /// <summary>
    /// Preços do produto: melhor preço, média e anúncios.
    /// </summary>
    /// <remarks>
    /// No admin vêm todos os anúncios. Sem login, só os que o site pode mostrar: ficam de fora os inativos, os
    /// sem preço e os com preço suspeito, e o erro da coleta não aparece. Um produto desativado responde 404.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpGet("{id:guid}/prices")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseProductPricesJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPrices(
        [FromServices] IGetPricesByProductUseCase useCase,
        [FromRoute] Guid id)
    {
        var result = await useCase.Execute(id, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Histórico de preços do produto para o gráfico, separado por anúncio.
    /// </summary>
    /// <remarks>
    /// Sem login, ficam de fora os anúncios inativos e o preço atual que estiver suspeito, e um produto
    /// desativado responde 404.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    /// <param name="days">Quantos dias para trás (máximo 730).</param>
    [HttpGet("{id:guid}/prices/history")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ResponsePriceHistoryJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPriceHistory(
        [FromServices] IGetPriceHistoryUseCase useCase,
        [FromRoute] Guid id,
        [FromQuery] int days = 90)
    {
        var result = await useCase.Execute(id, days, onlyVisible: User.IsAdmin() == false);

        return Ok(result);
    }

    /// <summary>
    /// Cadastra um anúncio do produto numa loja, ainda sem preço.
    /// </summary>
    /// <remarks>
    /// O preço é lançado depois, em listings/{id}/prices.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPost("{id:guid}/listings")]
    [ProducesResponseType(typeof(ResponseListingJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateListing(
        [FromServices] ICreateListingUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestListingJson request)
    {
        var result = await useCase.Execute(id, request);

        return Created(string.Empty, result);
    }

    /// <summary>
    /// Lança os preços do produto em várias lojas de uma vez, criando os anúncios que faltam.
    /// </summary>
    /// <remarks>
    /// A loja vem pelo nome e precisa estar cadastrada; o anúncio que já existe é reconhecido pelo link. Com
    /// dryRun true, só confere: devolve o que aconteceria em cada linha, sem gravar. Com false, grava tudo
    /// ou, se alguma linha tiver erro, nada. Anúncios que não vieram não mudam.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPost("{id:guid}/listings/import")]
    [ProducesResponseType(typeof(List<ResponseImportedListingJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ImportListings(
        [FromServices] IImportListingsUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestImportListingsJson request)
    {
        var result = await useCase.Execute(id, request);

        return Ok(result);
    }

    /// <summary>
    /// Exclui o produto.
    /// </summary>
    /// <remarks>
    /// Remove o produto e a ligação dele com os componentes. Os componentes e as compatibilidades
    /// continuam existindo, porque podem fazer parte de outros produtos. O produto também sai das
    /// comparações, e a que ficar com menos de 2 produtos deixa de aparecer no site. Os anúncios e o
    /// histórico de preços dele são apagados. Se o produto ainda estiver na planilha do catálogo, a próxima
    /// importação cria ele de novo, sem os preços.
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

    /// <summary>
    /// Adiciona imagens próprias ao produto (ex.: foto do kit montado).
    /// </summary>
    /// <remarks>
    /// Só é preciso quando o produto tem foto própria: sem ela, o produto usa as imagens dos
    /// componentes. As imagens entram no fim da lista, na ordem enviada; a primeira é a principal.
    /// Links que o produto já tem são ignorados, e o limite é de 20 imagens. Se a aba Products
    /// tiver a coluna ImageUrls (ou ImageUrl), a próxima importação substitui a lista pela da planilha.
    /// A resposta traz só as imagens próprias do produto.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPost("{id:guid}/images")]
    [ProducesResponseType(typeof(ResponseImagesJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddImages(
        [FromServices] IAddProductImagesUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestAddImagesJson request)
    {
        var result = await useCase.Execute(id, request);

        return Ok(result);
    }

    /// <summary>
    /// Grava o link do vídeo de review do produto no YouTube. Enviar vazio remove o vídeo.
    /// </summary>
    /// <remarks>
    /// Aceita links do youtube.com e do youtu.be. A importação da planilha não altera o link.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPut("{id:guid}/youtube")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateYoutubeUrl(
        [FromServices] IUpdateProductYoutubeUrlUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestUpdateYoutubeUrlJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Grava o texto do review do produto, em HTML (como sai do editor do admin). Enviar vazio
    /// remove o texto.
    /// </summary>
    /// <remarks>
    /// O site limpa o HTML antes de exibir, deixando só títulos, parágrafos, negrito, itálico,
    /// listas, citações e links. A importação da planilha não altera o texto.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPut("{id:guid}/review")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateReview(
        [FromServices] IUpdateProductReviewUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestUpdateReviewJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Grava a visão geral do produto, em texto simples. Enviar vazio remove o texto.
    /// </summary>
    /// <remarks>
    /// As quebras de linha são mantidas. A coluna Notes da aba Products é obrigatória na
    /// planilha, então a próxima importação sempre substitui este texto pelo da planilha.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPut("{id:guid}/notes")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateNotes(
        [FromServices] IUpdateProductNotesUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestUpdateProductNotesJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }

    /// <summary>
    /// Ativa ou desativa o produto no site.
    /// </summary>
    /// <remarks>
    /// Desativar não apaga nada: review, imagens, anúncios e preços continuam guardados. A importação da
    /// planilha não altera essa escolha.
    /// </remarks>
    /// <param name="id">Id do produto.</param>
    [HttpPut("{id:guid}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateActive(
        [FromServices] IUpdateProductActiveUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestUpdateProductActiveJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }
}
