namespace NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

public sealed record CategoryListFilter(
    int Page = 1,
    int PageSize = 20,
    Guid? ParentCategoryId = null,
    bool RootOnly = false,
    bool? IsActive = null,
    string? Search = null,
    bool SortDescending = false
);
