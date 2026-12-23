using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;

public sealed class DeleteProductImageHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public DeleteProductImageHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        DeleteProductImageCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        if (!product.Images.Any(existing => existing.Id == command.ImageId))
        {
            throw new NotFoundException("Product image was not found.");
        }

        product.RemoveImage(command.ImageId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
