using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockItems;

public sealed class GetStockItemsHandler
{
    private readonly IStockItemRepository _stockItemRepository;

    public GetStockItemsHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async Task<PagedResult<StockItemDto>> HandleAsync(
        GetStockItemsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Page < 1)
        {
            throw new ValidationException("Page must be at least 1.");
        }

        if (query.PageSize < 1 || query.PageSize > 100)
        {
            throw new ValidationException("Page size must be between 1 and 100.");
        }

        var filter = new StockItemListFilter(
            query.Page,
            query.PageSize,
            query.InStockOnly,
            query.LowStockOnly);

        var (items, totalCount) = await _stockItemRepository.GetPagedAsync(
            filter,
            cancellationToken);

        var dtos = items.Select(item => item.ToDto()).ToList();

        return PagedResult<StockItemDto>.Create(
            dtos,
            query.Page,
            query.PageSize,
            totalCount);
    }
}
