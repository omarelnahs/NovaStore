using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReleaseReservation;

public sealed class ReleaseReservationHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public ReleaseReservationHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        ReleaseReservationCommand command,
        CancellationToken cancellationToken = default)
    {
        var stockItem = await _stockItemRepository.GetByReservationIdWithDetailsAsync(
            command.ReservationId,
            cancellationToken);

        if (stockItem is null)
        {
            throw new NotFoundException("Stock reservation was not found.");
        }

        stockItem.ReleaseReservation(
            command.ReservationId,
            DateTime.UtcNow,
            command.Reason);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
