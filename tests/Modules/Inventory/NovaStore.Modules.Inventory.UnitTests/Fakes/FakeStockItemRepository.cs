using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;
using NovaStore.Modules.Inventory.Domain.Entities;
using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.UnitTests.Fakes;

internal sealed class FakeStockItemRepository : IStockItemRepository
{
    public List<StockItem> Items { get; } = new();

    public Task<StockItem?> GetByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(i => i.ProductVariantId == productVariantId));
    }

    public Task<StockItem?> GetByVariantIdWithDetailsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(i => i.ProductVariantId == productVariantId));
    }

    public Task<StockItem?> GetByReservationIdWithDetailsAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(i => i.Reservations.Any(r => r.Id == reservationId)));
    }

    public Task<IReadOnlyList<StockItem>> GetItemsWithExpiredReservationsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<StockItem> expired = Items
            .Where(i => i.Reservations.Any(r => r.Status == ReservationStatus.Active && r.ExpiresAtUtc <= utcNow))
            .ToList();

        return Task.FromResult(expired);
    }

    public Task<(IReadOnlyList<StockItem> Items, int TotalCount)> GetPagedAsync(
        StockItemListFilter filter,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<StockItem> query = Items;

        if (filter.InStockOnly)
        {
            query = query.Where(i => i.AvailableQuantity > 0);
        }

        if (filter.LowStockOnly)
        {
            query = query.Where(i => i.IsLowStock);
        }

        var list = query.ToList();
        var totalCount = list.Count;

        IReadOnlyList<StockItem> page = list
            .OrderByDescending(i => i.UpdatedAtUtc)
            .ThenBy(i => i.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return Task.FromResult((page, totalCount));
    }

    public Task<bool> ExistsByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.Any(i => i.ProductVariantId == productVariantId));
    }

    public Task AddAsync(
        StockItem stockItem,
        CancellationToken cancellationToken = default)
    {
        Items.Add(stockItem);
        return Task.CompletedTask;
    }
}
