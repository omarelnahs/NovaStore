using NovaStore.Modules.Catalog.Application.DTOs.Common;
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetAllProducts;

public sealed class GetAllProductsHandler
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<ProductDto>> HandleAsync(
        GetAllProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Page < 1)
        {
            throw new ValidationException("Page must be at least 1.");
        }

        if (query.PageSize < 1 || query.PageSize > 100)
        {
            throw new ValidationException("Page size must be between 1 and 100.");
        }

        if (query.CategoryId == Guid.Empty)
        {
            throw new ValidationException("Category ID cannot be empty.");
        }

        var normalizedSortBy = query.SortBy?.Trim().ToLowerInvariant() switch
        {
            null or "" or "name" => "name",
            "createdat" => "createdat",
            "updatedat" => "updatedat",
            _ => throw new ValidationException(
                "Sort by must be 'name', 'createdAt', or 'updatedAt'.")
        };

        var sortDescending = query.SortDirection?.Trim().ToLowerInvariant() switch
        {
            null or "" or "asc" => false,
            "desc" => true,
            _ => throw new ValidationException(
                "Sort direction must be 'asc' or 'desc'.")
        };

        var filter = new ProductListFilter(
            query.Page,
            query.PageSize,
            query.CategoryId,
            query.Status,
            query.Search,
            normalizedSortBy,
            sortDescending);

        var (products, totalCount) = await _productRepository.GetPagedAsync(
            filter,
            cancellationToken);

        var items = products
            .Select(product => product.ToDto())
            .ToList();

        return PagedResult<ProductDto>.Create(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }
}
