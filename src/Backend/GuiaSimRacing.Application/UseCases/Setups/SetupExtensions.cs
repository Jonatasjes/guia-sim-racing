using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Setups;

/// <summary>Validação e conversões compartilhadas por criar e editar.</summary>
internal static class SetupExtensions
{
    /// <summary>Valida os campos e confere no banco se os produtos existem.</summary>
    public static async Task ValidateAndThrowOnFailures(this RequestSetupJson request, IProductReadOnlyRepository productRepository)
    {
        var result = new RequestSetupValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var types = await productRepository.GetTypesByIds(request.ProductIds);

        if (types.Count != request.ProductIds.Count)
            throw new ErrorOnValidationException([ResourceMessagesException.SETUP_PRODUCTS_NOT_FOUND]);
    }

    /// <summary>Copia os dados do pedido, menos o slug, que tem regra própria ao criar e ao editar.</summary>
    public static void CopyFrom(this Setup setup, RequestSetupJson request)
    {
        setup.Title = request.Title.Trim();
        setup.Summary = TrimToNull(request.Summary);
        setup.Content = TrimToNull(request.Content);
        setup.Status = (DomainEnums.SetupStatus)request.Status;
        setup.Platforms = request.Platforms.Aggregate(
            DomainEnums.Platform.None,
            (all, platform) => all | Enum.Parse<DomainEnums.Platform>(platform.ToString()));
        setup.UpdatedAt = DateTime.UtcNow;
        setup.SetProducts(request.ProductIds);
    }

    private static string? TrimToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
