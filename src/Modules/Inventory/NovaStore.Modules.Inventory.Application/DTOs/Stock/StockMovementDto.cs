using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record StockMovementDto(
    Guid Id,
    StockMovementType Type,
    int Quantity,
    int QuantityOnHandAfter,
    int QuantityReservedAfter,
    string? ReferenceId,
    string? Reason,
    DateTime CreatedAtUtc
);
