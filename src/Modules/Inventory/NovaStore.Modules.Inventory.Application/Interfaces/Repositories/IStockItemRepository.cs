using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

public interface IStockItemRepository
{
    Task<StockItem?> GetByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default);

    Task<StockItem?> GetByVariantIdWithDetailsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default);

    Task<StockItem?> GetByReservationIdWithDetailsAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockItem>> GetItemsWithExpiredReservationsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<StockItem> Items, int TotalCount)> GetPagedAsync(
        StockItemListFilter filter,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        StockItem stockItem,
        CancellationToken cancellationToken = default);
}
