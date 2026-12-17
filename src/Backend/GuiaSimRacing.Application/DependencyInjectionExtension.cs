using GuiaSimRacing.Application.UseCases.Catalog.Import;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.GetPaginated;
using Microsoft.Extensions.DependencyInjection;

namespace GuiaSimRacing.Application;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddUseCases();

        return services;
    }

    private static void AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IImportCatalogUseCase, ImportCatalogUseCase>();
        services.AddScoped<IGetPaginatedProductsUseCase, GetPaginatedProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
    }
}
