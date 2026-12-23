using Microsoft.Extensions.DependencyInjection;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.ChangeCategoryStatus;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetAllCategories;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetCategoryById;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetCategoryBySlug;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ActivateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ArchiveProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ChangeProductVariantStatus;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.MoveProductToDraft;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.SetPrimaryProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetAllProducts;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetProductById;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetProductBySlug;

namespace NovaStore.Modules.Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogApplication(
        this IServiceCollection services)
    {
        // Category Handlers
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<GetAllCategoriesHandler>();
        services.AddScoped<GetCategoryByIdHandler>();
        services.AddScoped<GetCategoryBySlugHandler>();
        services.AddScoped<UpdateCategoryHandler>();
        services.AddScoped<ChangeCategoryStatusHandler>();
        services.AddScoped<DeleteCategoryHandler>();

        // Product Command Handlers
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<UpdateProductHandler>();
        services.AddScoped<ActivateProductHandler>();
        services.AddScoped<MoveProductToDraftHandler>();
        services.AddScoped<ArchiveProductHandler>();

        // Product Variant Command Handlers
        services.AddScoped<AddProductVariantHandler>();
        services.AddScoped<UpdateProductVariantHandler>();
        services.AddScoped<ChangeProductVariantStatusHandler>();
        services.AddScoped<DeleteProductVariantHandler>();

        // Product Image Command Handlers
        services.AddScoped<AddProductImageHandler>();
        services.AddScoped<UpdateProductImageHandler>();
        services.AddScoped<SetPrimaryProductImageHandler>();
        services.AddScoped<DeleteProductImageHandler>();

        // Product Query Handlers
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<GetProductBySlugHandler>();
        services.AddScoped<GetAllProductsHandler>();

        return services;
    }
}
