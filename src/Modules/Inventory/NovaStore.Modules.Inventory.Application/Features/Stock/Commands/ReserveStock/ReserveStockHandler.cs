using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReserveStock;

public sealed class ReserveStockHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public ReserveStockHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockReservationDto> HandleAsync(
        ReserveStockCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        if (request.ProductVariantId == Guid.Empty)
        {
            throw new ValidationException("Product variant ID cannot be empty.");
        }

        if (request.TtlMinutes < 1 || request.TtlMinutes > 1440)
        {
            throw new ValidationException("TTL minutes must be between 1 and 1440.");
        }

        var stockItem = await _stockItemRepository.GetByVariantIdWithDetailsAsync(
            request.ProductVariantId,
            cancellationToken);

        if (stockItem is null)
        {
            throw new NotFoundException("Stock item for this product variant was not found.");
        }

        var now = DateTime.UtcNow;

        // Free up any stale holds before checking availability.
        stockItem.ExpireStaleReservations(now);

        var reservation = stockItem.Reserve(
            request.ReferenceId,
            request.Quantity,
            now.AddMinutes(request.TtlMinutes),
            now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation.ToDto(stockItem.ProductVariantId);
    }
}
