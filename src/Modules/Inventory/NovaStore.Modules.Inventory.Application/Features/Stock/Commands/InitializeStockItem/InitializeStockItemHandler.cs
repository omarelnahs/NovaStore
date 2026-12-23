using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;
using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.InitializeStockItem;

public sealed class InitializeStockItemHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IVariantExistenceChecker _variantExistenceChecker;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public InitializeStockItemHandler(
        IStockItemRepository stockItemRepository,
        IVariantExistenceChecker variantExistenceChecker,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _variantExistenceChecker = variantExistenceChecker;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockItemDto> HandleAsync(
        InitializeStockItemCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        if (request.ProductVariantId == Guid.Empty)
        {
            throw new ValidationException("Product variant ID cannot be empty.");
        }

        var variantExists = await _variantExistenceChecker.VariantExistsAsync(
            request.ProductVariantId,
            cancellationToken);

        if (!variantExists)
        {
            throw new NotFoundException("The specified product variant does not exist.");
        }

        var stockExists = await _stockItemRepository.ExistsByVariantIdAsync(
            request.ProductVariantId,
            cancellationToken);

        if (stockExists)
        {
            throw new ConflictException("A stock item for this product variant already exists.");
        }

        var stockItem = new StockItem(
            request.ProductVariantId,
            request.InitialQuantity,
            request.LowStockThreshold);

        await _stockItemRepository.AddAsync(stockItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return stockItem.ToDto();
    }
}
