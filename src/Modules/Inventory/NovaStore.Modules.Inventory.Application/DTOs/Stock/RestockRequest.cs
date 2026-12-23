using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Inventory.Application.DTOs.Stock;

public sealed record RestockRequest(
    [Range(1, int.MaxValue)]
    int Quantity,

    [StringLength(500)]
    string? Reason = null
);
