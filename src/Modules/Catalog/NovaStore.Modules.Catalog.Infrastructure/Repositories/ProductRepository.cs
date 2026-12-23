
using Microsoft.EntityFrameworkCore;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Infrastructure.Persistence;

namespace NovaStore.Modules.Catalog.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _context;

    public ProductRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .FirstOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public async Task<Product?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsSplitQuery()
            .Include(product => product.Variants)
                .ThenInclude(variant => variant.Options)
            .Include(product => product.Images)
            .FirstOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public async Task<Product?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await _context.Products
            .AsNoTracking()
            .AsSplitQuery()
            .Include(product => product.Variants)
                .ThenInclude(variant => variant.Options)
            .Include(product => product.Images)
            .FirstOrDefaultAsync(
                product => product.Slug == normalizedSlug,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductListFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .AsNoTracking()
            .AsQueryable();

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == filter.CategoryId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(product => product.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();

            query = query.Where(product =>
                product.Name.Contains(term) ||
                product.Slug.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = filter.SortBy?.Trim().ToLowerInvariant() switch
        {
            "createdat" => filter.SortDescending
                ? query.OrderByDescending(product => product.CreatedAtUtc).ThenBy(product => product.Id)
                : query.OrderBy(product => product.CreatedAtUtc).ThenBy(product => product.Id),

            "updatedat" => filter.SortDescending
                ? query.OrderByDescending(product => product.UpdatedAtUtc).ThenBy(product => product.Id)
                : query.OrderBy(product => product.UpdatedAtUtc).ThenBy(product => product.Id),

            _ => filter.SortDescending
                ? query.OrderByDescending(product => product.Name).ThenBy(product => product.Id)
                : query.OrderBy(product => product.Name).ThenBy(product => product.Id)
        };

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeProductId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var query = _context.Products
            .Where(product => product.Slug == normalizedSlug);

        if (excludeProductId.HasValue)
        {
            query = query.Where(
                product => product.Id != excludeProductId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(
                product => product.CategoryId == categoryId,
                cancellationToken);
    }

    public async Task<bool> ExistsVariantBySkuAsync(
        string sku,
        Guid? excludeVariantId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();

        var query = _context.ProductVariants
            .AsNoTracking()
            .Where(variant => variant.SKU == normalizedSku);

        if (excludeVariantId.HasValue)
        {
            query = query.Where(
                variant => variant.Id != excludeVariantId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsVariantByIdAsync(
        Guid variantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProductVariants
            .AsNoTracking()
            .AnyAsync(variant => variant.Id == variantId, cancellationToken);
    }

    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(
            product,
            cancellationToken);
    }

    public void Remove(Product product)
    {
        _context.Products.Remove(product);
    }
}
