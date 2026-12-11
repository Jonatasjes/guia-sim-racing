using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products;

internal static class ProductExtensions
{
    public static void ApplyChanges(
        this Domain.Entities.Product product,
        RequestProductJson request,
        IEnumerable<Domain.Entities.Category> categories)
    {
        product.Name = request.Name;
        product.Brand = NullIfEmpty(request.Brand);
        product.Model = NullIfEmpty(request.Model);
        product.Tier = (Domain.Enums.ProductTier)request.Tier;
        product.ReviewContent = NullIfEmpty(request.ReviewContent);
        product.YoutubeUrl = NullIfEmpty(request.YoutubeUrl);
        product.ImageUrl = NullIfEmpty(request.ImageUrl);

        product.Categories.Clear();

        foreach (var category in categories)
            product.Categories.Add(category);
    }

    public static async Task<List<Domain.Entities.Category>> GetByIdsOrThrow(
        this ICategoryUpdateOnlyRepository repository,
        IEnumerable<Guid> ids)
    {
        var distinctIds = ids.Distinct().ToList();

        var categories = await repository.GetByIds(distinctIds);

        if (categories.Count != distinctIds.Count)
            throw new ErrorOnValidationException([ResourceMessagesException.CATEGORIES_NOT_FOUND]);

        return categories;
    }

    public static void ValidateAndThrowOnFailures(this RequestProductJson request)
    {
        var result = new ProductValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).ToList());
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
