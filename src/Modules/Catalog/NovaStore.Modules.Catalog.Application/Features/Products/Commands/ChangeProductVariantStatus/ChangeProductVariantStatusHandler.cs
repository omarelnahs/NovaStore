using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.ChangeProductVariantStatus;

public sealed class ChangeProductVariantStatusHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public ChangeProductVariantStatusHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        ChangeProductVariantStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.ProductId,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        if (!product.Variants.Any(existing => existing.Id == command.VariantId))
        {
            throw new NotFoundException("Product variant was not found.");
        }

        if (command.IsActive)
        {
            product.ActivateVariant(command.VariantId);
        }
        else
        {
            product.DeactivateVariant(command.VariantId);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
