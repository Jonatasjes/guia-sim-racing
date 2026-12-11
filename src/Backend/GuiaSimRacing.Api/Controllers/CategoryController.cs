using Asp.Versioning;
using GuiaSimRacing.Application.UseCases.Categories.GetAll;
using GuiaSimRacing.Application.UseCases.Categories.Register;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GuiaSimRacing.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/categories")]
[ApiController]
public class CategoryController : ControllerBase
{
    /// <summary>
    /// Lista todas as categorias, em ordem alfabética.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseCategoriesJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllCategoriesUseCase useCase)
    {
        var result = await useCase.Execute();

        return Ok(result);
    }

    /// <summary>
    /// Cadastra uma nova categoria.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredCategoryJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] IRegisterCategoryUseCase useCase,
        [FromBody] RequestCategoryJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }
}
