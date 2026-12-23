using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestockItem;

public sealed class RestockItemHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public RestockItemHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockItemDto> HandleAsync(
        RestockItemCommand command,
        CancellationToken cancellationToken = default)
    {
        var stockItem = await _stockItemRepository.GetByVariantIdAsync(
            command.ProductVariantId,
            cancellationToken);

        if (stockItem is null)
        {
            throw new NotFoundException("Stock item for this product variant was not found.");
        }

        stockItem.Restock(command.Request.Quantity, command.Request.Reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return stockItem.ToDto();
    }
}
