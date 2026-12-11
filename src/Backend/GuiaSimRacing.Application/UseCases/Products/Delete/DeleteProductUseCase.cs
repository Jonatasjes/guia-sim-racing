using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.Delete;

public class DeleteProductUseCase : IDeleteProductUseCase
{
    private readonly IProductWriteOnlyRepository _repository;

    public DeleteProductUseCase(IProductWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(Guid id)
    {
        var deleted = await _repository.DeleteById(id);

        if (deleted == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);
    }
}
