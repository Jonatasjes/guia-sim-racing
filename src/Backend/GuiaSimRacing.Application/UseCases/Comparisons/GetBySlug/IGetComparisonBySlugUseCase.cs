using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetBySlug;

public interface IGetComparisonBySlugUseCase
{
    Task<ResponseComparisonPageJson> Execute(string slug);
}
