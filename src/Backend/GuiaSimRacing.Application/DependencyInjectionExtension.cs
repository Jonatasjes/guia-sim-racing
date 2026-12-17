using GuiaSimRacing.Application.UseCases.Catalog.Import;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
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
        services.AddScoped<IFilterProductsUseCase, FilterProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
        services.AddScoped<IDeleteProductUseCase, DeleteProductUseCase>();
    }
}
