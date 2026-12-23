using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductVariant;

public sealed class AddProductVariantHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public AddProductVariantHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductVariantDto> HandleAsync(
        AddProductVariantCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        var request = command.Request;
        var normalizedSku = request.SKU.Trim().ToUpperInvariant();

        var skuExists = await _productRepository.ExistsVariantBySkuAsync(
            normalizedSku,
            cancellationToken: cancellationToken);

        if (skuExists)
        {
            throw new ConflictException(
                $"Variant with SKU '{normalizedSku}' already exists.");
        }

        var variant = new ProductVariant(
            request.SKU,
            request.Price,
            request.CompareAtPrice);

        if (request.Options is not null)
        {
            foreach (var option in request.Options)
            {
                variant.AddOption(option.Name, option.Value);
            }
        }

        product.AddVariant(variant);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return variant.ToDto();
    }
}
