using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateNotes;

public interface IUpdateProductNotesUseCase
{
    Task Execute(Guid productId, RequestUpdateProductNotesJson request);
}
