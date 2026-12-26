using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Comparisons;

/// <summary>Validação e conversões compartilhadas pelos casos de uso de comparação.</summary>
internal static class ComparisonExtensions
{
    /// <summary>Valida os campos e confere no banco se os produtos existem e são do mesmo tipo.</summary>
    public static async Task ValidateAndThrowOnFailures(this RequestComparisonJson request, IProductReadOnlyRepository productRepository)
    {
        var result = new RequestComparisonValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var types = await productRepository.GetTypesByIds(request.ProductIds);

        if (types.Count != request.ProductIds.Count)
            throw new ErrorOnValidationException([ResourceMessagesException.COMPARISON_PRODUCTS_NOT_FOUND]);

        if (types.Values.Distinct().Count() > 1)
            throw new ErrorOnValidationException([ResourceMessagesException.COMPARISON_PRODUCTS_DIFFERENT_TYPES]);
    }

    /// <summary>Copia os dados do pedido, menos o slug, que tem regra própria ao criar e ao editar.</summary>
    public static void CopyFrom(this Comparison comparison, RequestComparisonJson request)
    {
        comparison.Title = request.Title.Trim();
        comparison.Summary = TrimToNull(request.Summary);
        comparison.Content = TrimToNull(request.Content);
        comparison.YoutubeUrl = TrimToNull(request.YoutubeUrl);
        comparison.Status = (DomainEnums.ComparisonStatus)request.Status;
        comparison.UpdatedAt = DateTime.UtcNow;
        comparison.SyncProducts(request.ProductIds);
    }

    public static ResponseComparisonSummaryJson ToSummaryResponse(this Comparison comparison) =>
        comparison.ToSummaryResponse<ResponseComparisonSummaryJson>();

    public static ResponseComparisonJson ToResponse(this Comparison comparison)
    {
        var response = comparison.ToSummaryResponse<ResponseComparisonJson>();
        response.Content = comparison.Content;
        response.YoutubeUrl = comparison.YoutubeUrl;

        return response;
    }

    /// <summary>Só para comparações visíveis no site, em que todos os produtos são do mesmo tipo.</summary>
    public static ResponseComparisonPageJson ToPageResponse(
        this Comparison comparison, IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts) => new()
    {
        Id = comparison.Id,
        Slug = comparison.Slug,
        Title = comparison.Title,
        Summary = comparison.Summary,
        Content = comparison.Content,
        YoutubeUrl = comparison.YoutubeUrl,
        ProductType = (CommunicationEnums.ProductType)comparison.Products.First().Product.ProductType,
        UpdatedAt = comparison.UpdatedAt,
        Products = comparison.OrderedProducts()
            .Select(product => product.ToComparisonResponse(standaloneProducts))
            .ToList()
    };

    private static T ToSummaryResponse<T>(this Comparison comparison) where T : ResponseComparisonSummaryJson, new() => new()
    {
        Id = comparison.Id,
        Slug = comparison.Slug,
        Title = comparison.Title,
        Summary = comparison.Summary,
        Status = (CommunicationEnums.ComparisonStatus)comparison.Status,
        IsPending = comparison.HasValidProducts() == false,
        UpdatedAt = comparison.UpdatedAt,
        Products = comparison.OrderedProducts()
            .Select(product => product.ToSummaryResponse())
            .ToList()
    };

    private static IEnumerable<Product> OrderedProducts(this Comparison comparison)
    {
        return comparison.Products
            .OrderBy(comparisonProduct => comparisonProduct.DisplayOrder)
            .Select(comparisonProduct => comparisonProduct.Product);
    }

    /// <summary>Deixa os produtos iguais aos do pedido, na mesma ordem, mexendo só no que mudou.</summary>
    private static void SyncProducts(this Comparison comparison, List<Guid> productIds)
    {
        foreach (var current in comparison.Products.ToList())
        {
            if (productIds.Contains(current.ProductId) == false)
                comparison.Products.Remove(current);
        }

        for (var index = 0; index < productIds.Count; index++)
        {
            var current = comparison.Products.FirstOrDefault(comparisonProduct => comparisonProduct.ProductId == productIds[index]);

            if (current is null)
                comparison.Products.Add(new ComparisonProduct { ProductId = productIds[index], DisplayOrder = (short)index });
            else
                current.DisplayOrder = (short)index;
        }
    }

    private static string? TrimToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
