using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Reviews.GetPaginated;

public interface IGetPaginatedReviewsUseCase
{
    Task<ResponseListPaginatedJson<ResponseProductReviewJson>> Execute(int page, int pageSize);
}
