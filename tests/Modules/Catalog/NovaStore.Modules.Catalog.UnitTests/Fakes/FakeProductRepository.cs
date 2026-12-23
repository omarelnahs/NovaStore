using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.UnitTests.Fakes;

internal sealed class FakeProductRepository : IProductRepository
{
    public List<Product> Products { get; } = new();

    public Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Products.FirstOrDefault(p => p.Id == id));
    }

    public Task<Product?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Products.FirstOrDefault(p => p.Id == id));
    }

    public Task<Product?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        return Task.FromResult(Products.FirstOrDefault(p => p.Slug == normalizedSlug));
    }

    public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductListFilter filter,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Product> query = Products;

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(p => p.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Slug.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var list = query.ToList();
        var totalCount = list.Count;

        var ordered = filter.SortBy?.Trim().ToLowerInvariant() switch
        {
            "createdat" => filter.SortDescending
                ? list.OrderByDescending(p => p.CreatedAtUtc).ThenBy(p => p.Id)
                : list.OrderBy(p => p.CreatedAtUtc).ThenBy(p => p.Id),

            "updatedat" => filter.SortDescending
                ? list.OrderByDescending(p => p.UpdatedAtUtc).ThenBy(p => p.Id)
                : list.OrderBy(p => p.UpdatedAtUtc).ThenBy(p => p.Id),

            _ => filter.SortDescending
                ? list.OrderByDescending(p => p.Name).ThenBy(p => p.Id)
                : list.OrderBy(p => p.Name).ThenBy(p => p.Id)
        };

        IReadOnlyList<Product> items = ordered
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return Task.FromResult((items, totalCount));
    }

    public Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeProductId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var exists = Products.Any(p =>
            p.Slug == normalizedSlug &&
            (!excludeProductId.HasValue || p.Id != excludeProductId.Value));

        return Task.FromResult(exists);
    }

    public Task<bool> ExistsByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Products.Any(p => p.CategoryId == categoryId));
    }

    public Task<bool> ExistsVariantBySkuAsync(
        string sku,
        Guid? excludeVariantId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        var exists = Products
            .SelectMany(p => p.Variants)
            .Any(v =>
                v.SKU.Equals(normalizedSku, StringComparison.OrdinalIgnoreCase) &&
                (!excludeVariantId.HasValue || v.Id != excludeVariantId.Value));

        return Task.FromResult(exists);
    }

    public Task<bool> ExistsVariantByIdAsync(
        Guid variantId,
        CancellationToken cancellationToken = default)
    {
        var exists = Products
            .SelectMany(p => p.Variants)
            .Any(v => v.Id == variantId);

        return Task.FromResult(exists);
    }

    public Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        Products.Add(product);
        return Task.CompletedTask;
    }

    public void Remove(Product product)
    {
        Products.Remove(product);
    }
}
