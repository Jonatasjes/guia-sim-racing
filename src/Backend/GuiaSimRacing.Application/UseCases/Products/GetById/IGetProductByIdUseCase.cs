using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.GetById;

public interface IGetProductByIdUseCase
{
    /// <param name="onlyVisible">true: só o que o site pode mostrar a um visitante.</param>
    Task<ResponseProductJson> Execute(Guid id, bool onlyVisible);

    /// <param name="slug">Endereço do produto no site.</param>
    /// <param name="onlyVisible">true: só o que o site pode mostrar a um visitante.</param>
    Task<ResponseProductJson> Execute(string slug, bool onlyVisible);
}
