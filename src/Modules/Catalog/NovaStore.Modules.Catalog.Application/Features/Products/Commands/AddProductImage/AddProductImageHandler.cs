using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;

public sealed class AddProductImageHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public AddProductImageHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductImageDto> HandleAsync(
        AddProductImageCommand command,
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

        var image = new ProductImage(request.ImageUrl, request.SortOrder);
        image.SetPrimary(request.IsPrimary);

        if (request.IsPrimary && product.Images.Any(existing => existing.IsPrimary))
        {
            await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                product.ClearPrimaryImage();
                await _unitOfWork.SaveChangesAsync(ct);

                product.AddImage(image);
                await _unitOfWork.SaveChangesAsync(ct);
            }, cancellationToken);
        }
        else
        {
            product.AddImage(image);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return image.ToDto();
    }
}
