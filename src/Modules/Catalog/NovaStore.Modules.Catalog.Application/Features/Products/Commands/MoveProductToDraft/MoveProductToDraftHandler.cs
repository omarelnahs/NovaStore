using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.MoveProductToDraft;

public sealed class MoveProductToDraftHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public MoveProductToDraftHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        MoveProductToDraftCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
            return false;

        product.MoveToDraft();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
