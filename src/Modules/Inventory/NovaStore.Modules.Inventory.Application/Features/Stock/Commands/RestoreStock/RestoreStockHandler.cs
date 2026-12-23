using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestoreStock;

public sealed class RestoreStockHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public RestoreStockHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockItemDto> HandleAsync(
        RestoreStockCommand command,
        CancellationToken cancellationToken = default)
    {
        var stockItem = await _stockItemRepository.GetByVariantIdAsync(
            command.ProductVariantId,
            cancellationToken);

        if (stockItem is null)
        {
            throw new NotFoundException("Stock item for this product variant was not found.");
        }

        var request = command.Request;

        stockItem.RestoreStock(request.Quantity, request.ReferenceId, request.Reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return stockItem.ToDto();
    }
}
