using GuiaSimRacing.Application.UseCases.Catalog.Export;
using GuiaSimRacing.Application.UseCases.Catalog.Import;
using GuiaSimRacing.Application.UseCases.Catalog.Summary;
using GuiaSimRacing.Application.UseCases.Components.AddImages;
using GuiaSimRacing.Application.UseCases.Components.Filter;
using GuiaSimRacing.Application.UseCases.Components.GetById;
using GuiaSimRacing.Application.UseCases.Products.AddImages;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.UpdateNotes;
using GuiaSimRacing.Application.UseCases.Products.UpdateReview;
using GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;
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
        services.AddScoped<IExportCatalogUseCase, ExportCatalogUseCase>();
        services.AddScoped<IGetCatalogSummaryUseCase, GetCatalogSummaryUseCase>();
        services.AddScoped<IFilterProductsUseCase, FilterProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
        services.AddScoped<IDeleteProductUseCase, DeleteProductUseCase>();
        services.AddScoped<IAddProductImagesUseCase, AddProductImagesUseCase>();
        services.AddScoped<IUpdateProductYoutubeUrlUseCase, UpdateProductYoutubeUrlUseCase>();
        services.AddScoped<IUpdateProductReviewUseCase, UpdateProductReviewUseCase>();
        services.AddScoped<IUpdateProductNotesUseCase, UpdateProductNotesUseCase>();
        services.AddScoped<IAddComponentImagesUseCase, AddComponentImagesUseCase>();
        services.AddScoped<IFilterComponentsUseCase, FilterComponentsUseCase>();
        services.AddScoped<IGetComponentByIdUseCase, GetComponentByIdUseCase>();
    }
}
