namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record StockItemDto(
    Guid Id,
    Guid ProductVariantId,
    int QuantityOnHand,
    int QuantityReserved,
    int AvailableQuantity,
    int LowStockThreshold,
    bool IsInStock,
    bool IsLowStock,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);
