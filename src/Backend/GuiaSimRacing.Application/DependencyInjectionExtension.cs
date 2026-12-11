using GuiaSimRacing.Application.UseCases.Categories.Delete;
using GuiaSimRacing.Application.UseCases.Categories.GetAll;
using GuiaSimRacing.Application.UseCases.Categories.Register;
using GuiaSimRacing.Application.UseCases.Categories.Update;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.Patch;
using GuiaSimRacing.Application.UseCases.Products.Register;
using GuiaSimRacing.Application.UseCases.Products.Update;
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
        services.AddScoped<IRegisterProductUseCase, RegisterProductUseCase>();
        services.AddScoped<IFilterProductsUseCase, FilterProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
        services.AddScoped<IPatchProductUseCase, PatchProductUseCase>();
        services.AddScoped<IDeleteProductUseCase, DeleteProductUseCase>();

        services.AddScoped<IRegisterCategoryUseCase, RegisterCategoryUseCase>();
        services.AddScoped<IGetAllCategoriesUseCase, GetAllCategoriesUseCase>();
        services.AddScoped<IUpdateCategoryUseCase, UpdateCategoryUseCase>();
        services.AddScoped<IDeleteCategoryUseCase, DeleteCategoryUseCase>();
    }
}
