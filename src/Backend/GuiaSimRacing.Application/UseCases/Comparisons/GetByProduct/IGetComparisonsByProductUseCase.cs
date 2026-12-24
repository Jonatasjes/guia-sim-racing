using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetByProduct;

public interface IGetComparisonsByProductUseCase
{
    Task<List<ResponseComparisonSummaryJson>> Execute(Guid productId);
}
