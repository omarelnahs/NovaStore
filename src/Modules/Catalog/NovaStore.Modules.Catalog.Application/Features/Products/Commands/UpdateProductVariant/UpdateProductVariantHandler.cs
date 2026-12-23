using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductVariant;

public sealed class UpdateProductVariantHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public UpdateProductVariantHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductVariantDto> HandleAsync(
        UpdateProductVariantCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        var variant = product.Variants.FirstOrDefault(
            existing => existing.Id == command.VariantId);

        if (variant is null)
        {
            throw new NotFoundException("Product variant was not found.");
        }

        var request = command.Request;
        var normalizedSku = request.SKU.Trim().ToUpperInvariant();

        var skuExists = await _productRepository.ExistsVariantBySkuAsync(
            normalizedSku,
            command.VariantId,
            cancellationToken);

        if (skuExists)
        {
            throw new ConflictException(
                $"Variant with SKU '{normalizedSku}' already exists.");
        }

        var options = (request.Options ?? Array.Empty<ProductVariantOptionRequest>())
            .Select(option => (option.Name, option.Value));

        product.UpdateVariant(
            command.VariantId,
            request.SKU,
            request.Price,
            request.CompareAtPrice,
            options);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return variant.ToDto();
    }
}
