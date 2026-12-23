using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.ActivateProduct;

public sealed class ActivateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public ActivateProductHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        ActivateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdWithDetailsAsync(
            command.Id,
            cancellationToken);

        if (product is null)
            return false;

        product.Activate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
