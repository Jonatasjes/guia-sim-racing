using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Sellers.Update;

public interface IUpdateSellerUseCase
{
    Task Execute(Guid id, RequestSellerJson request);
}
