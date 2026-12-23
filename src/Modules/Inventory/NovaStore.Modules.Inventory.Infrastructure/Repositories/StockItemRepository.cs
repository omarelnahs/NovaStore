using Microsoft.EntityFrameworkCore;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;
using NovaStore.Modules.Inventory.Domain.Entities;
using NovaStore.Modules.Inventory.Domain.Enums;
using NovaStore.Modules.Inventory.Infrastructure.Persistence;

namespace NovaStore.Modules.Inventory.Infrastructure.Repositories;

public sealed class StockItemRepository : IStockItemRepository
{
    private readonly InventoryDbContext _context;

    public StockItemRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<StockItem?> GetByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .FirstOrDefaultAsync(
                item => item.ProductVariantId == productVariantId,
                cancellationToken);
    }

    public async Task<StockItem?> GetByVariantIdWithDetailsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .AsSplitQuery()
            .Include(item => item.Reservations)
            .Include(item => item.Movements)
            .FirstOrDefaultAsync(
                item => item.ProductVariantId == productVariantId,
                cancellationToken);
    }

    public async Task<StockItem?> GetByReservationIdWithDetailsAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .AsSplitQuery()
            .Include(item => item.Reservations)
            .Include(item => item.Movements)
            .FirstOrDefaultAsync(
                item => item.Reservations.Any(r => r.Id == reservationId),
                cancellationToken);
    }

    public async Task<IReadOnlyList<StockItem>> GetItemsWithExpiredReservationsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .Include(item => item.Reservations)
            .Where(item => item.Reservations.Any(
                r => r.Status == ReservationStatus.Active && r.ExpiresAtUtc <= utcNow))
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<StockItem> Items, int TotalCount)> GetPagedAsync(
        StockItemListFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StockItems
            .AsNoTracking()
            .AsQueryable();

        if (filter.InStockOnly)
        {
            query = query.Where(item => item.QuantityOnHand - item.QuantityReserved > 0);
        }

        if (filter.LowStockOnly)
        {
            query = query.Where(item =>
                item.LowStockThreshold > 0 &&
                item.QuantityOnHand - item.QuantityReserved <= item.LowStockThreshold);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(item => item.UpdatedAtUtc)
            .ThenBy(item => item.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsByVariantIdAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .AsNoTracking()
            .AnyAsync(item => item.ProductVariantId == productVariantId, cancellationToken);
    }

    public async Task AddAsync(
        StockItem stockItem,
        CancellationToken cancellationToken = default)
    {
        await _context.StockItems.AddAsync(stockItem, cancellationToken);
    }
}
