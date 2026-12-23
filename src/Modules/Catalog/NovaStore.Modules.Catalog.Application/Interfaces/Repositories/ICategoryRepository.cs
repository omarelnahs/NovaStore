using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Category?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        CategoryListFilter filter,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeCategoryId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default);

    Task<bool> HasProductsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<bool> HasChildCategoriesAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<Guid?> GetParentCategoryIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    void Remove(Category category);
}