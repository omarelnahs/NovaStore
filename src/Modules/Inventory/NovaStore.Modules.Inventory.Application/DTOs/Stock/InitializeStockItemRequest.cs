using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record InitializeStockItemRequest(
    Guid ProductVariantId,

    [Range(0, int.MaxValue)]
    int InitialQuantity = 0,

    [Range(0, int.MaxValue)]
    int LowStockThreshold = 0
);
