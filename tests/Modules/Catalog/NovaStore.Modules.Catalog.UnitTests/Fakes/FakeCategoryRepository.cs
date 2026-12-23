using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.UnitTests.Fakes;

internal sealed class FakeCategoryRepository : ICategoryRepository
{
    public List<Category> Categories { get; } = new();

    public HashSet<Guid> ProductsCategoryIds { get; } = new();

    public Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Categories.FirstOrDefault(c => c.Id == id));
    }

    public Task<Category?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        return Task.FromResult(Categories.FirstOrDefault(c => c.Slug == normalizedSlug));
    }

    public Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        CategoryListFilter filter,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Category> query = Categories;

        if (filter.RootOnly)
        {
            query = query.Where(c => c.ParentCategoryId == null);
        }
        else if (filter.ParentCategoryId.HasValue)
        {
            query = query.Where(c => c.ParentCategoryId == filter.ParentCategoryId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(c =>
                c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Slug.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var list = query.ToList();
        var totalCount = list.Count;

        var ordered = filter.SortDescending
            ? list.OrderByDescending(c => c.Name).ThenBy(c => c.Id)
            : list.OrderBy(c => c.Name).ThenBy(c => c.Id);

        IReadOnlyList<Category> items = ordered
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return Task.FromResult((items, totalCount));
    }

    public Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeCategoryId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var exists = Categories.Any(c =>
            c.Slug == normalizedSlug &&
            (!excludeCategoryId.HasValue || c.Id != excludeCategoryId.Value));

        return Task.FromResult(exists);
    }

    public Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        Categories.Add(category);
        return Task.CompletedTask;
    }

    public Task<bool> HasProductsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ProductsCategoryIds.Contains(categoryId));
    }

    public Task<bool> HasChildCategoriesAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Categories.Any(c => c.ParentCategoryId == categoryId));
    }

    public Task<Guid?> GetParentCategoryIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var parentId = Categories.FirstOrDefault(c => c.Id == id)?.ParentCategoryId;
        return Task.FromResult(parentId);
    }

    public void Remove(Category category)
    {
        Categories.Remove(category);
    }
}
