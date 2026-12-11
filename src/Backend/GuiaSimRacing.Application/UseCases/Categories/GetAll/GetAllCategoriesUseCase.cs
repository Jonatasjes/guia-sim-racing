using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Category;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Categories.GetAll;

public class GetAllCategoriesUseCase : IGetAllCategoriesUseCase
{
    private readonly ICategoryReadOnlyRepository _repository;

    public GetAllCategoriesUseCase(ICategoryReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseCategoriesJson> Execute()
    {
        var categories = await _repository.GetAll();

        return new ResponseCategoriesJson
        {
            Categories = categories.Adapt<List<ResponseCategoryJson>>()
        };
    }
}
