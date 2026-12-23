using NovaStore.Modules.Inventory.Application.DTOs.Stock;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.InitializeStockItem;

public sealed record InitializeStockItemCommand(
    InitializeStockItemRequest Request
);
