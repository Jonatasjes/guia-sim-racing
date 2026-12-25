using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.GetById;

public class GetProductByIdUseCase : IGetProductByIdUseCase
{
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly ICompatibilityReadOnlyRepository _compatibilityRepository;

    public GetProductByIdUseCase(
        IProductReadOnlyRepository productRepository,
        ICompatibilityReadOnlyRepository compatibilityRepository)
    {
        _productRepository = productRepository;
        _compatibilityRepository = compatibilityRepository;
    }

    public async Task<ResponseProductJson> Execute(Guid id, bool onlyVisible)
    {
        var product = await _productRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        if (onlyVisible && product.IsActive == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var componentIds = product.Components
            .Select(productComponent => productComponent.ComponentId)
            .ToList();

        var compatibilities = await _compatibilityRepository.GetByComponentIds(componentIds);

        // Todos os componentes que aparecem na resposta: os do produto, os das compatibilidades e as
        // peças combinadas (câmbio + freio de mão). Os que também são vendidos sozinhos recebem o id
        // do produto avulso, para o front linkar a página deles.
        var referencedComponentIds = compatibilities
            .SelectMany(compatibility => new Guid?[] { compatibility.SourceId, compatibility.TargetId, compatibility.RequiredId })
            .Concat(product.Components.Select(productComponent => productComponent.Component switch
            {
                Shifter shifter => shifter.CombinedWithId,
                Handbrake handbrake => handbrake.CombinedWithId,
                _ => null
            }))
            .OfType<Guid>()
            .Concat(componentIds)
            .Distinct()
            .ToList();

        var standaloneProductIds = await _productRepository.GetStandaloneProductIdsByComponentIds(referencedComponentIds, onlyVisible);

        return product.ToResponse(compatibilities, standaloneProductIds);
    }
}
