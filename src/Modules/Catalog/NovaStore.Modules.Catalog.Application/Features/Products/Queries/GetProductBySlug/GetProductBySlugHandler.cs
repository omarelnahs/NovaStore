using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetProductBySlug;

public sealed class GetProductBySlugHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductBySlugHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDetailsDto?> HandleAsync(
        GetProductBySlugQuery query,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetBySlugAsync(
            query.Slug,
            cancellationToken);

        return product?.ToDetailsDto();
    }
}
