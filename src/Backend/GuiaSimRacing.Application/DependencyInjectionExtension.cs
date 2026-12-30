using GuiaSimRacing.Application.UseCases.Auth;
using GuiaSimRacing.Application.UseCases.Auth.ChangePassword;
using GuiaSimRacing.Application.UseCases.Auth.Login;
using GuiaSimRacing.Application.UseCases.Catalog.Export;
using GuiaSimRacing.Application.UseCases.Catalog.Import;
using GuiaSimRacing.Application.UseCases.Catalog.Summary;
using GuiaSimRacing.Application.UseCases.Comparisons.Create;
using GuiaSimRacing.Application.UseCases.Comparisons.Delete;
using GuiaSimRacing.Application.UseCases.Comparisons.GetById;
using GuiaSimRacing.Application.UseCases.Comparisons.GetByProduct;
using GuiaSimRacing.Application.UseCases.Comparisons.GetBySlug;
using GuiaSimRacing.Application.UseCases.Comparisons.GetPaginated;
using GuiaSimRacing.Application.UseCases.Comparisons.Update;
using GuiaSimRacing.Application.UseCases.Components.AddImages;
using GuiaSimRacing.Application.UseCases.Components.Filter;
using GuiaSimRacing.Application.UseCases.Components.GetById;
using GuiaSimRacing.Application.UseCases.Home;
using GuiaSimRacing.Application.UseCases.Listings.AddPrice;
using GuiaSimRacing.Application.UseCases.Listings.ConfirmPrice;
using GuiaSimRacing.Application.UseCases.Listings.Create;
using GuiaSimRacing.Application.UseCases.Listings.DeletePrice;
using GuiaSimRacing.Application.UseCases.Listings.GetActive;
using GuiaSimRacing.Application.UseCases.Listings.Import;
using GuiaSimRacing.Application.UseCases.Listings.RegisterError;
using GuiaSimRacing.Application.UseCases.Listings.Update;
using GuiaSimRacing.Application.UseCases.Prices.GetByProduct;
using GuiaSimRacing.Application.UseCases.Prices.GetHistory;
using GuiaSimRacing.Application.UseCases.Prices.GetPaginated;
using GuiaSimRacing.Application.UseCases.Prices.GetSummary;
using GuiaSimRacing.Application.UseCases.Products.AddImages;
using GuiaSimRacing.Application.UseCases.Products.Delete;
using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Application.UseCases.Products.GetById;
using GuiaSimRacing.Application.UseCases.Products.UpdateActive;
using GuiaSimRacing.Application.UseCases.Products.UpdateNotes;
using GuiaSimRacing.Application.UseCases.Products.UpdateReview;
using GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;
using GuiaSimRacing.Application.UseCases.Reviews.GetPaginated;
using GuiaSimRacing.Application.UseCases.Sellers.Create;
using GuiaSimRacing.Application.UseCases.Sellers.GetAll;
using GuiaSimRacing.Application.UseCases.Sellers.GetSoldBy;
using GuiaSimRacing.Application.UseCases.Sellers.Update;
using GuiaSimRacing.Application.UseCases.Setups;
using GuiaSimRacing.Application.UseCases.Setups.Create;
using GuiaSimRacing.Application.UseCases.Setups.Delete;
using GuiaSimRacing.Application.UseCases.Setups.GetAll;
using GuiaSimRacing.Application.UseCases.Setups.GetById;
using GuiaSimRacing.Application.UseCases.Setups.GetBySlug;
using GuiaSimRacing.Application.UseCases.Setups.Update;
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
        services.AddScoped<CredentialVerifier>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
        services.AddScoped<IImportCatalogUseCase, ImportCatalogUseCase>();
        services.AddScoped<IExportCatalogUseCase, ExportCatalogUseCase>();
        services.AddScoped<IGetCatalogSummaryUseCase, GetCatalogSummaryUseCase>();
        services.AddScoped<IGetHomeUseCase, GetHomeUseCase>();
        services.AddScoped<IFilterProductsUseCase, FilterProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
        services.AddScoped<IDeleteProductUseCase, DeleteProductUseCase>();
        services.AddScoped<IAddProductImagesUseCase, AddProductImagesUseCase>();
        services.AddScoped<IUpdateProductYoutubeUrlUseCase, UpdateProductYoutubeUrlUseCase>();
        services.AddScoped<IUpdateProductReviewUseCase, UpdateProductReviewUseCase>();
        services.AddScoped<IUpdateProductNotesUseCase, UpdateProductNotesUseCase>();
        services.AddScoped<IUpdateProductActiveUseCase, UpdateProductActiveUseCase>();
        services.AddScoped<IAddComponentImagesUseCase, AddComponentImagesUseCase>();
        services.AddScoped<IFilterComponentsUseCase, FilterComponentsUseCase>();
        services.AddScoped<IGetComponentByIdUseCase, GetComponentByIdUseCase>();
        services.AddScoped<IGetPaginatedComparisonsUseCase, GetPaginatedComparisonsUseCase>();
        services.AddScoped<IGetComparisonByIdUseCase, GetComparisonByIdUseCase>();
        services.AddScoped<IGetComparisonBySlugUseCase, GetComparisonBySlugUseCase>();
        services.AddScoped<IGetComparisonsByProductUseCase, GetComparisonsByProductUseCase>();
        services.AddScoped<ICreateComparisonUseCase, CreateComparisonUseCase>();
        services.AddScoped<IUpdateComparisonUseCase, UpdateComparisonUseCase>();
        services.AddScoped<IDeleteComparisonUseCase, DeleteComparisonUseCase>();
        services.AddScoped<SetupResponseBuilder>();
        services.AddScoped<IGetAllSetupsUseCase, GetAllSetupsUseCase>();
        services.AddScoped<IGetSetupByIdUseCase, GetSetupByIdUseCase>();
        services.AddScoped<IGetSetupBySlugUseCase, GetSetupBySlugUseCase>();
        services.AddScoped<ICreateSetupUseCase, CreateSetupUseCase>();
        services.AddScoped<IUpdateSetupUseCase, UpdateSetupUseCase>();
        services.AddScoped<IDeleteSetupUseCase, DeleteSetupUseCase>();
        services.AddScoped<IGetPaginatedReviewsUseCase, GetPaginatedReviewsUseCase>();
        services.AddScoped<ICreateSellerUseCase, CreateSellerUseCase>();
        services.AddScoped<IGetAllSellersUseCase, GetAllSellersUseCase>();
        services.AddScoped<IGetSoldByNamesUseCase, GetSoldByNamesUseCase>();
        services.AddScoped<IUpdateSellerUseCase, UpdateSellerUseCase>();
        services.AddScoped<IAddListingPriceUseCase, AddListingPriceUseCase>();
        services.AddScoped<IConfirmListingPriceUseCase, ConfirmListingPriceUseCase>();
        services.AddScoped<IDeleteListingPriceUseCase, DeleteListingPriceUseCase>();
        services.AddScoped<IGetActiveListingsUseCase, GetActiveListingsUseCase>();
        services.AddScoped<ICreateListingUseCase, CreateListingUseCase>();
        services.AddScoped<IImportListingsUseCase, ImportListingsUseCase>();
        services.AddScoped<IRegisterCollectionErrorUseCase, RegisterCollectionErrorUseCase>();
        services.AddScoped<IUpdateListingUseCase, UpdateListingUseCase>();
        services.AddScoped<IGetPricesByProductUseCase, GetPricesByProductUseCase>();
        services.AddScoped<IGetPriceHistoryUseCase, GetPriceHistoryUseCase>();
        services.AddScoped<IGetPaginatedPricesUseCase, GetPaginatedPricesUseCase>();
        services.AddScoped<IGetPriceSummaryUseCase, GetPriceSummaryUseCase>();
    }
}
