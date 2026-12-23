using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ExpireStaleReservations;

public sealed class ExpireStaleReservationsHandler
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IInventoryUnitOfWork _unitOfWork;

    public ExpireStaleReservationsHandler(
        IStockItemRepository stockItemRepository,
        IInventoryUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ExpireReservationsResultDto> HandleAsync(
        ExpireStaleReservationsCommand command,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var items = await _stockItemRepository.GetItemsWithExpiredReservationsAsync(
            now,
            cancellationToken);

        var totalExpired = 0;

        foreach (var item in items)
        {
            totalExpired += item.ExpireStaleReservations(now);
        }

        if (totalExpired > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new ExpireReservationsResultDto(totalExpired);
    }
}
