using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Components.GetById;

/// <summary>O componente com ficha do tipo, imagens, compatibilidades e os produtos que o contêm.</summary>
public class GetComponentByIdUseCase : IGetComponentByIdUseCase
{
    private readonly IComponentReadOnlyRepository _componentRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly ICompatibilityReadOnlyRepository _compatibilityRepository;

    public GetComponentByIdUseCase(
        IComponentReadOnlyRepository componentRepository,
        IProductReadOnlyRepository productRepository,
        ICompatibilityReadOnlyRepository compatibilityRepository)
    {
        _componentRepository = componentRepository;
        _productRepository = productRepository;
        _compatibilityRepository = compatibilityRepository;
    }

    public async Task<ResponseComponentDetailJson> Execute(Guid id)
    {
        var component = await _componentRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.COMPONENT_NOT_FOUND);

        var compatibilities = await _compatibilityRepository.GetByComponentIds([id]);
        var products = await _productRepository.GetByComponentId(id);

        // Peças que aparecem na resposta: a própria, as das compatibilidades e a combinada.
        // As vendidas sozinhas recebem o id do produto avulso, para o front linkar.
        var referencedComponentIds = compatibilities
            .SelectMany(compatibility => new Guid?[] { compatibility.SourceId, compatibility.TargetId, compatibility.RequiredId })
            .Append(component switch
            {
                Shifter shifter => shifter.CombinedWithId,
                Handbrake handbrake => handbrake.CombinedWithId,
                _ => null
            })
            .OfType<Guid>()
            .Append(id)
            .Distinct()
            .ToList();

        var standaloneProductIds = await _productRepository.GetStandaloneProductIdsByComponentIds(referencedComponentIds);

        var response = component.ToComponentResponse<ResponseComponentDetailJson>(compatibilities, standaloneProductIds);
        response.Products = products.Select(product => product.ToComponentProductResponse(id)).ToList();

        return response;
    }
}
