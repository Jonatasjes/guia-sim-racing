using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Catalog.Export;
using GuiaSimRacing.Application.UseCases.Catalog.Import;
using GuiaSimRacing.Application.UseCases.Catalog.Summary;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog")]
[ApiController]
public class CatalogController : ControllerBase
{
    private const long MAX_FILE_SIZE = 20 * 1024 * 1024;
    private const string XLSX_CONTENT_TYPE = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// Importa a planilha do catálogo (.xlsx) e cadastra ou atualiza componentes, produtos,
    /// composição dos produtos e compatibilidades, usando o SKU como chave.
    /// </summary>
    /// <remarks>
    /// A planilha precisa ter as abas WheelBases, SteeringWheels, Pedals, Shifters, Handbrakes,
    /// Accessories, Cockpits, Seats, MonitorStands, Products, ProductComponents e Compatibility,
    /// com os cabeçalhos na linha 1. As abas Cockpits, Seats e MonitorStands não têm a coluna Connection.
    /// A importação é tudo ou nada: se alguma linha tiver erro, nada é salvo e a resposta lista
    /// todos os erros com aba, linha e campo. O review (texto e vídeo) não faz parte da planilha:
    /// as colunas ReviewContent e YoutubeUrl, se existirem, são ignoradas.
    /// </remarks>
    /// <param name="file">Planilha do catálogo em formato .xlsx.</param>
    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MAX_FILE_SIZE)]
    [ProducesResponseType(typeof(ResponseImportCatalogJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Import(
        [FromServices] IImportCatalogUseCase useCase,
        IFormFile? file)
    {
        await using var buffer = new MemoryStream();

        if (file is not null)
            await file.CopyToAsync(buffer);

        buffer.Position = 0;

        var result = await useCase.Execute(file is null ? null : buffer);

        return Ok(result);
    }

    /// <summary>
    /// Exporta o catálogo inteiro (.xlsx) no mesmo formato da importação: as mesmas abas, os mesmos
    /// cabeçalhos e os valores em português, incluindo a coluna opcional ImageUrls.
    /// </summary>
    /// <remarks>
    /// Dá para editar a planilha exportada e importar de volta. Importar sem mudar nada deixa o
    /// catálogo igual. O review (texto e vídeo) não faz parte da planilha: é editado só pelo admin.
    /// </remarks>
    [HttpGet("export")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, XLSX_CONTENT_TYPE)]
    public async Task<IActionResult> Export([FromServices] IExportCatalogUseCase useCase)
    {
        var file = await useCase.Execute();

        return File(file, XLSX_CONTENT_TYPE, $"catalogo-guia-sim-racing-{DateTime.UtcNow:yyyy-MM-dd}.xlsx");
    }

    /// <summary>
    /// Resumo do catálogo para o painel inicial: totais de produtos, componentes e
    /// compatibilidades, produtos por tipo e por marca, quantos estão sem imagem e a data da
    /// última importação.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ResponseCatalogSummaryJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromServices] IGetCatalogSummaryUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }
}
