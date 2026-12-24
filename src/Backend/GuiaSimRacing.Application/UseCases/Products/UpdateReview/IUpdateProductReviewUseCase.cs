using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateReview;

public interface IUpdateProductReviewUseCase
{
    Task Execute(Guid productId, RequestUpdateReviewJson request);
}
