using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.CommitReservation;

public sealed class CommitReservationHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public CommitReservationHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        CommitReservationCommand command,
        CancellationToken cancellationToken = default)
    {
        var stockItem = await _stockItemRepository.GetByReservationIdWithDetailsAsync(
            command.ReservationId,
            cancellationToken);

        if (stockItem is null)
        {
            throw new NotFoundException("Stock reservation was not found.");
        }

        stockItem.CommitReservation(command.ReservationId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
