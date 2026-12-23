using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Application.Features.Stock;

internal static class InventoryMappings
{
    public static StockItemDto ToDto(this StockItem item)
    {
        return new StockItemDto(
            item.Id,
            item.ProductVariantId,
            item.QuantityOnHand,
            item.QuantityReserved,
            item.AvailableQuantity,
            item.LowStockThreshold,
            item.IsInStock,
            item.IsLowStock,
            item.CreatedAtUtc,
            item.UpdatedAtUtc);
    }

    public static StockItemDetailsDto ToDetailsDto(this StockItem item)
    {
        var reservations = item.Reservations
            .OrderByDescending(r => r.CreatedAtUtc)
            .ThenByDescending(r => r.Id)
            .Select(r => r.ToDto(item.ProductVariantId))
            .ToList();

        var movements = item.Movements
            .OrderByDescending(m => m.CreatedAtUtc)
            .ThenByDescending(m => m.Id)
            .Select(m => m.ToDto())
            .ToList();

        return new StockItemDetailsDto(
            item.Id,
            item.ProductVariantId,
            item.QuantityOnHand,
            item.QuantityReserved,
            item.AvailableQuantity,
            item.LowStockThreshold,
            item.IsInStock,
            item.IsLowStock,
            item.CreatedAtUtc,
            item.UpdatedAtUtc,
            reservations,
            movements);
    }

    public static StockReservationDto ToDto(
        this StockReservation reservation,
        Guid productVariantId)
    {
        return new StockReservationDto(
            reservation.Id,
            reservation.StockItemId,
            productVariantId,
            reservation.ReferenceId,
            reservation.Quantity,
            reservation.Status,
            reservation.CreatedAtUtc,
            reservation.ExpiresAtUtc,
            reservation.ResolvedAtUtc);
    }

    public static StockMovementDto ToDto(this StockMovement movement)
    {
        return new StockMovementDto(
            movement.Id,
            movement.Type,
            movement.Quantity,
            movement.QuantityOnHandAfter,
            movement.QuantityReservedAfter,
            movement.ReferenceId,
            movement.Reason,
            movement.CreatedAtUtc);
    }
}
