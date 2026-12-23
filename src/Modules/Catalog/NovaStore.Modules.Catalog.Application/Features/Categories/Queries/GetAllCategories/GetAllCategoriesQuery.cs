namespace NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetAllCategories;

public sealed record GetAllCategoriesQuery(
    int Page = 1,
    int PageSize = 20,
    Guid? ParentCategoryId = null,
    bool RootOnly = false,
    bool? IsActive = null,
    string? Search = null,
    string? SortDirection = null
);
