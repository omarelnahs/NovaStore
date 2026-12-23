using NovaStore.Modules.Catalog.Domain.Enums;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetAllProducts;

public sealed record GetAllProductsQuery(
    int Page = 1,
    int PageSize = 20,
    Guid? CategoryId = null,
    ProductStatus? Status = null,
    string? Search = null,
    string? SortBy = null,
    string? SortDirection = null
);
