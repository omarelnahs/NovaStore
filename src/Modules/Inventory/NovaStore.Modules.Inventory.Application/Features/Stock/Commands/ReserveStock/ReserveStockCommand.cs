using NovaStore.Modules.Inventory.Application.DTOs.Stock;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReserveStock;

public sealed record ReserveStockCommand(
    ReserveStockRequest Request
);
