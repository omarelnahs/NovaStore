using NovaStore.Modules.Inventory.Application.DTOs.Stock;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestoreStock;

public sealed record RestoreStockCommand(
    Guid ProductVariantId,
    RestoreStockRequest Request
);
