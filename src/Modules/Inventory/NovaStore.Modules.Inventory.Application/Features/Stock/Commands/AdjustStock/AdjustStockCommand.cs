using NovaStore.Modules.Inventory.Application.DTOs.Stock;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.AdjustStock;

public sealed record AdjustStockCommand(
    Guid ProductVariantId,
    AdjustStockRequest Request
);
