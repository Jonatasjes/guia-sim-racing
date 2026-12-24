using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Sellers.Create;

public interface ICreateSellerUseCase
{
    Task<ResponseSellerJson> Execute(RequestSellerJson request);
}
