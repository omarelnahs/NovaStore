namespace NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockItems;

public sealed record GetStockItemsQuery(
    int Page = 1,
    int PageSize = 20,
    bool InStockOnly = false,
    bool LowStockOnly = false
);
