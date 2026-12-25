using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetBySlug;

/// <summary>Busca a comparação para a página dela no site, com a ficha de cada produto.</summary>
public class GetComparisonBySlugUseCase : IGetComparisonBySlugUseCase
{
    private readonly IComparisonReadOnlyRepository _comparisonRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetComparisonBySlugUseCase(
        IComparisonReadOnlyRepository comparisonRepository,
        IProductReadOnlyRepository productRepository)
    {
        _comparisonRepository = comparisonRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseComparisonPageJson> Execute(string slug)
    {
        var comparison = await _comparisonRepository.GetVisibleBySlug(slug)
            ?? throw new NotFoundException(ResourceMessagesException.COMPARISON_NOT_FOUND);

        // Os componentes dos produtos e as peças combinadas (câmbio + freio de mão). Os que também
        // são vendidos sozinhos recebem o id do produto avulso, para o front linkar a página deles.
        var componentIds = comparison.Products
            .SelectMany(comparisonProduct => comparisonProduct.Product.Components)
            .SelectMany(productComponent => new Guid?[]
            {
                productComponent.ComponentId,
                productComponent.Component switch
                {
                    Shifter shifter => shifter.CombinedWithId,
                    Handbrake handbrake => handbrake.CombinedWithId,
                    _ => null
                }
            })
            .OfType<Guid>()
            .Distinct()
            .ToList();

        var standaloneProductIds = await _productRepository.GetStandaloneProductIdsByComponentIds(componentIds, onlyActive: true);

        return comparison.ToPageResponse(standaloneProductIds);
    }
}
