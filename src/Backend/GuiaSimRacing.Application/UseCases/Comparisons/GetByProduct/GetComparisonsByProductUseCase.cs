using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetByProduct;

/// <summary>Lista as comparações visíveis no site em que o produto aparece.</summary>
public class GetComparisonsByProductUseCase : IGetComparisonsByProductUseCase
{
    private readonly IComparisonReadOnlyRepository _comparisonRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetComparisonsByProductUseCase(
        IComparisonReadOnlyRepository comparisonRepository,
        IProductReadOnlyRepository productRepository)
    {
        _comparisonRepository = comparisonRepository;
        _productRepository = productRepository;
    }

    public async Task<List<ResponseComparisonSummaryJson>> Execute(Guid productId)
    {
        if (await _productRepository.ExistsById(productId, onlyActive: true) == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var comparisons = await _comparisonRepository.GetVisibleByProductId(productId);

        return comparisons.Select(comparison => comparison.ToSummaryResponse()).ToList();
    }
}
