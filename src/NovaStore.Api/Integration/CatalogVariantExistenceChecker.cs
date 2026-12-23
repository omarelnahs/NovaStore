using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Inventory.Application.Interfaces;

namespace NovaStore.Api.Integration;

public sealed class CatalogVariantExistenceChecker : IVariantExistenceChecker
{
    private readonly IProductRepository _productRepository;

    public CatalogVariantExistenceChecker(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Task<bool> VariantExistsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return _productRepository.ExistsVariantByIdAsync(
            productVariantId,
            cancellationToken);
    }
}
