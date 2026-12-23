using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record ReserveStockRequest(
    Guid ProductVariantId,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string ReferenceId,

    [Range(1, int.MaxValue)]
    int Quantity,

    [Range(1, 1440)]
    int TtlMinutes = 15
);
