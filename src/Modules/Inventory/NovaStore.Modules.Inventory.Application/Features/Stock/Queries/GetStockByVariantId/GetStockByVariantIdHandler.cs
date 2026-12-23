using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockByVariantId;

public sealed class GetStockByVariantIdHandler
{
    private readonly IStockItemRepository _stockItemRepository;

    public GetStockByVariantIdHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async Task<StockItemDetailsDto?> HandleAsync(
        GetStockByVariantIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var stockItem = await _stockItemRepository.GetByVariantIdWithDetailsAsync(
            query.ProductVariantId,
            cancellationToken);

        return stockItem?.ToDetailsDto();
    }
}
