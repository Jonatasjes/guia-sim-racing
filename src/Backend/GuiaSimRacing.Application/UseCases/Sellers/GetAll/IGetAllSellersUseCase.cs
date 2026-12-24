using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Sellers.GetAll;

public interface IGetAllSellersUseCase
{
    Task<List<ResponseSellerJson>> Execute();
}
