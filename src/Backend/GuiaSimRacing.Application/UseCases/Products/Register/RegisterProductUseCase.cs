using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Products.Register;

public class RegisterProductUseCase : IRegisterProductUseCase
{
    private readonly IProductWriteOnlyRepository _repository;
    private readonly ICategoryUpdateOnlyRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterProductUseCase(
        IProductWriteOnlyRepository repository,
        ICategoryUpdateOnlyRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseRegisteredProductJson> Execute(RequestProductJson request)
    {
        request.ValidateAndThrowOnFailures();

        var categories = await _categoryRepository.GetByIdsOrThrow(request.CategoryIds);

        var product = new Domain.Entities.Product();
        product.ApplyChanges(request, categories);

        await _repository.Add(product);

        await _unitOfWork.Commit();

        return new ResponseRegisteredProductJson
        {
            Id = product.Id
        };
    }
}
