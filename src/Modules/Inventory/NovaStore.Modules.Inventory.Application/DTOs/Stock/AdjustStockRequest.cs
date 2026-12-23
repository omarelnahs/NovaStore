using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record AdjustStockRequest(
    [Range(0, int.MaxValue)]
    int QuantityOnHand,

    [Range(0, int.MaxValue)]
    int? LowStockThreshold = null,

    [StringLength(500)]
    string? Reason = null
);
