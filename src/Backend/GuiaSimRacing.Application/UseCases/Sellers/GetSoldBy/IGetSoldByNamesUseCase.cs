namespace GuiaSimRacing.Application.UseCases.Sellers.GetSoldBy;

public interface IGetSoldByNamesUseCase
{
    Task<List<string>> Execute(Guid sellerId);
}
