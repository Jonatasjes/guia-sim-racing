using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Listings.Import;

public interface IImportListingsUseCase
{
    Task<List<ResponseImportedListingJson>> Execute(Guid productId, RequestImportListingsJson request);
}
