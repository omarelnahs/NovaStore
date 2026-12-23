
using Microsoft.EntityFrameworkCore;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Infrastructure.Persistence;

namespace NovaStore.Modules.Catalog.Infrastructure.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly CatalogDbContext _context;

    public CategoryRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(
                category => category.Id == id,
                cancellationToken);
    }

    public async Task<Category?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                category => category.Slug == normalizedSlug,
                cancellationToken);
    }

    public async Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        CategoryListFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Categories
            .AsNoTracking()
            .AsQueryable();

        if (filter.RootOnly)
        {
            query = query.Where(category => category.ParentCategoryId == null);
        }
        else if (filter.ParentCategoryId.HasValue)
        {
            query = query.Where(
                category => category.ParentCategoryId == filter.ParentCategoryId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(category => category.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();

            query = query.Where(category =>
                category.Name.Contains(term) ||
                category.Slug.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = filter.SortDescending
            ? query.OrderByDescending(category => category.Name).ThenBy(category => category.Id)
            : query.OrderBy(category => category.Name).ThenBy(category => category.Id);

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeCategoryId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var query = _context.Categories
            .Where(category => category.Slug == normalizedSlug);

        if (excludeCategoryId.HasValue)
        {
            query = query.Where(
                category => category.Id != excludeCategoryId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        await _context.Categories.AddAsync(
            category,
            cancellationToken);
    }

    public async Task<bool> HasProductsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(
                product => product.CategoryId == categoryId,
                cancellationToken);
    }

    public async Task<bool> HasChildCategoriesAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AnyAsync(
                category => category.ParentCategoryId == categoryId,
                cancellationToken);
    }

    public async Task<Guid?> GetParentCategoryIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => category.ParentCategoryId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }
}
