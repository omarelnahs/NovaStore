using NovaStore.Modules.Catalog.Domain.Enums;

namespace NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

public sealed record ProductListFilter(
    int Page = 1,
    int PageSize = 20,
    Guid? CategoryId = null,
    ProductStatus? Status = null,
    string? Search = null,
    string? SortBy = null,
    bool SortDescending = false
);
