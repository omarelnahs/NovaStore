using NovaStore.Modules.Inventory.Application.DTOs.Stock;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestockItem;

public sealed record RestockItemCommand(
    Guid ProductVariantId,
    RestockRequest Request
);
