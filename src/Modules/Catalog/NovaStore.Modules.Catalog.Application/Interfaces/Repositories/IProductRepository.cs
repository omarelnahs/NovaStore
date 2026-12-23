
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Product?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductListFilter filter,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeProductId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsVariantBySkuAsync(
        string sku,
        Guid? excludeVariantId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsVariantByIdAsync(
        Guid variantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default);

    void Remove(Product product);
}
