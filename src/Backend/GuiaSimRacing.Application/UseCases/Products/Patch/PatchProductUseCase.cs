using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.Patch;

public class PatchProductUseCase : IPatchProductUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly ICategoryUpdateOnlyRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PatchProductUseCase(
        IProductUpdateOnlyRepository repository,
        ICategoryUpdateOnlyRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestPatchProductJson request)
    {
        var product = await _repository.GetById(id);

        if (product is null)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        // Junta o que veio no PATCH com o estado atual e valida o resultado
        // com as mesmas regras do cadastro e do PUT.
        var merged = new RequestProductJson
        {
            Name = request.Name ?? product.Name,
            Brand = request.Brand ?? product.Brand,
            Model = request.Model ?? product.Model,
            Tier = request.Tier ?? (Communication.Enums.ProductTier)product.Tier,
            ReviewContent = request.ReviewContent ?? product.ReviewContent,
            YoutubeUrl = request.YoutubeUrl ?? product.YoutubeUrl,
            ImageUrl = request.ImageUrl ?? product.ImageUrl,
            CategoryIds = request.CategoryIds ?? product.Categories.Select(category => category.Id).ToList()
        };

        merged.ValidateAndThrowOnFailures();

        var categories = request.CategoryIds is null
            ? product.Categories.ToList()
            : await _categoryRepository.GetByIdsOrThrow(request.CategoryIds);

        product.ApplyChanges(merged, categories);

        await _unitOfWork.Commit();
    }
}
