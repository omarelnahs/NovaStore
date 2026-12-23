using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record StockReservationDto(
    Guid Id,
    Guid StockItemId,
    Guid ProductVariantId,
    string ReferenceId,
    int Quantity,
    ReservationStatus Status,
    DateTime CreatedAtUtc,
    DateTime ExpiresAtUtc,
    DateTime? ResolvedAtUtc
);
