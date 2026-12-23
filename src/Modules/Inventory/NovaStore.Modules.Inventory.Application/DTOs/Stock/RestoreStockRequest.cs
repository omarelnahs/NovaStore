using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record RestoreStockRequest(
    [Range(1, int.MaxValue)]
    int Quantity,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string ReferenceId,

    [StringLength(500)]
    string? Reason = null
);
