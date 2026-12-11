using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Products.GetById;

public class GetProductByIdUseCase : IGetProductByIdUseCase
{
    private readonly IProductReadOnlyRepository _repository;

    public GetProductByIdUseCase(IProductReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseProductJson> Execute(Guid id)
    {
        var product = await _repository.GetById(id);

        if (product is null)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        return product.Adapt<ResponseProductJson>();
    }
}
