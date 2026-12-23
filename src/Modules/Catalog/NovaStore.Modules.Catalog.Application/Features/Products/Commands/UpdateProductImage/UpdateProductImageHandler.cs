using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductImage;

public sealed class UpdateProductImageHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public UpdateProductImageHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductImageDto> HandleAsync(
        UpdateProductImageCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        var image = product.Images.FirstOrDefault(
            existing => existing.Id == command.ImageId);

        if (image is null)
        {
            throw new NotFoundException("Product image was not found.");
        }

        var request = command.Request;

        if (request.IsPrimary &&
            !image.IsPrimary &&
            product.Images.Any(existing => existing.IsPrimary))
        {
            await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                product.ClearPrimaryImage();
                await _unitOfWork.SaveChangesAsync(ct);

                product.UpdateImage(
                    command.ImageId,
                    request.ImageUrl,
                    request.SortOrder,
                    true);

                await _unitOfWork.SaveChangesAsync(ct);
            }, cancellationToken);
        }
        else
        {
            product.UpdateImage(
                command.ImageId,
                request.ImageUrl,
                request.SortOrder,
                request.IsPrimary);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return image.ToDto();
    }
}
