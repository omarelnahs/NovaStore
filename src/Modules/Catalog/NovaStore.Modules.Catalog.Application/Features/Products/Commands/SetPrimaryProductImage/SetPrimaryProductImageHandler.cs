using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.SetPrimaryProductImage;

public sealed class SetPrimaryProductImageHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public SetPrimaryProductImageHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        SetPrimaryProductImageCommand command,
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

        if (image.IsPrimary)
            return;

        if (product.Images.Any(existing => existing.IsPrimary))
        {
            await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                product.ClearPrimaryImage();
                await _unitOfWork.SaveChangesAsync(ct);

                product.SetPrimaryImage(command.ImageId);
                await _unitOfWork.SaveChangesAsync(ct);
            }, cancellationToken);
        }
        else
        {
            product.SetPrimaryImage(command.ImageId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
