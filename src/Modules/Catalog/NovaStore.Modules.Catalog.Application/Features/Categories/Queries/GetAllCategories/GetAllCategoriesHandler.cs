using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.Modules.Catalog.Application.DTOs.Common;
using NovaStore.Modules.Catalog.Application.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetAllCategories;

public sealed class GetAllCategoriesHandler
{
    private readonly ICategoryRepository _categoryRepository;

    public GetAllCategoriesHandler(
        ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<CategoryDto>> HandleAsync(
        GetAllCategoriesQuery query,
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

        if (query.ParentCategoryId == Guid.Empty)
        {
            throw new ValidationException("Parent category ID cannot be empty.");
        }

        if (query.RootOnly && query.ParentCategoryId.HasValue)
        {
            throw new ValidationException(
                "Cannot filter by both rootOnly and parentCategoryId.");
        }

        var sortDescending = query.SortDirection?.Trim().ToLowerInvariant() switch
        {
            null or "" or "asc" => false,
            "desc" => true,
            _ => throw new ValidationException(
                "Sort direction must be 'asc' or 'desc'.")
        };

        var filter = new CategoryListFilter(
            query.Page,
            query.PageSize,
            query.ParentCategoryId,
            query.RootOnly,
            query.IsActive,
            query.Search,
            sortDescending);

        var (categories, totalCount) = await _categoryRepository.GetPagedAsync(
            filter,
            cancellationToken);

        var items = categories
            .Select(category => new CategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.ParentCategoryId,
                category.IsActive))
            .ToList();

        return PagedResult<CategoryDto>.Create(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }
}
