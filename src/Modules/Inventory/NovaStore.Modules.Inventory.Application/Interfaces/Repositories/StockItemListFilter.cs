namespace NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

public sealed record StockItemListFilter(
    int Page = 1,
    int PageSize = 20,
    bool InStockOnly = false,
    bool LowStockOnly = false
);
