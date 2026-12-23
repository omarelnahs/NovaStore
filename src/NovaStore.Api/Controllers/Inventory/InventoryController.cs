using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.AdjustStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.CommitReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ExpireStaleReservations;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.InitializeStockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReleaseReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReserveStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestoreStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockByVariantId;
using NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockItems;

namespace NovaStore.Api.Controllers.Inventory;

[ApiController]
[Route("api/inventory")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class InventoryController : ControllerBase
{
    private readonly GetStockItemsHandler _getStockItemsHandler;
    private readonly GetStockByVariantIdHandler _getStockByVariantIdHandler;
    private readonly InitializeStockItemHandler _initializeStockItemHandler;
    private readonly RestockItemHandler _restockItemHandler;
    private readonly AdjustStockHandler _adjustStockHandler;
    private readonly RestoreStockHandler _restoreStockHandler;
    private readonly ReserveStockHandler _reserveStockHandler;
    private readonly CommitReservationHandler _commitReservationHandler;
    private readonly ReleaseReservationHandler _releaseReservationHandler;
    private readonly ExpireStaleReservationsHandler _expireStaleReservationsHandler;

    public InventoryController(
        GetStockItemsHandler getStockItemsHandler,
        GetStockByVariantIdHandler getStockByVariantIdHandler,
        InitializeStockItemHandler initializeStockItemHandler,
        RestockItemHandler restockItemHandler,
        AdjustStockHandler adjustStockHandler,
        RestoreStockHandler restoreStockHandler,
        ReserveStockHandler reserveStockHandler,
        CommitReservationHandler commitReservationHandler,
        ReleaseReservationHandler releaseReservationHandler,
        ExpireStaleReservationsHandler expireStaleReservationsHandler)
    {
        _getStockItemsHandler = getStockItemsHandler;
        _getStockByVariantIdHandler = getStockByVariantIdHandler;
        _initializeStockItemHandler = initializeStockItemHandler;
        _restockItemHandler = restockItemHandler;
        _adjustStockHandler = adjustStockHandler;
        _restoreStockHandler = restoreStockHandler;
        _reserveStockHandler = reserveStockHandler;
        _commitReservationHandler = commitReservationHandler;
        _releaseReservationHandler = releaseReservationHandler;
        _expireStaleReservationsHandler = expireStaleReservationsHandler;
    }

    [HttpGet("items")]
    public async Task<ActionResult<PagedResult<StockItemDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool inStockOnly = false,
        [FromQuery] bool lowStockOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _getStockItemsHandler.HandleAsync(
            new GetStockItemsQuery(page, pageSize, inStockOnly, lowStockOnly),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("items/{productVariantId:guid}")]
    public async Task<ActionResult<StockItemDetailsDto>> GetByVariantId(
        Guid productVariantId,
        CancellationToken cancellationToken)
    {
        var item = await _getStockByVariantIdHandler.HandleAsync(
            new GetStockByVariantIdQuery(productVariantId),
            cancellationToken);

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost("items")]
    public async Task<ActionResult<StockItemDto>> Initialize(
        [FromBody] InitializeStockItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _initializeStockItemHandler.HandleAsync(
            new InitializeStockItemCommand(request),
            cancellationToken);

        return Created(
            $"/api/inventory/items/{item.ProductVariantId}",
            item);
    }

    [HttpPost("items/{productVariantId:guid}/restock")]
    public async Task<ActionResult<StockItemDto>> Restock(
        Guid productVariantId,
        [FromBody] RestockRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _restockItemHandler.HandleAsync(
            new RestockItemCommand(productVariantId, request),
            cancellationToken);

        return Ok(item);
    }

    [HttpPut("items/{productVariantId:guid}/adjust")]
    public async Task<ActionResult<StockItemDto>> Adjust(
        Guid productVariantId,
        [FromBody] AdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _adjustStockHandler.HandleAsync(
            new AdjustStockCommand(productVariantId, request),
            cancellationToken);

        return Ok(item);
    }

    [HttpPost("items/{productVariantId:guid}/restore")]
    public async Task<ActionResult<StockItemDto>> Restore(
        Guid productVariantId,
        [FromBody] RestoreStockRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _restoreStockHandler.HandleAsync(
            new RestoreStockCommand(productVariantId, request),
            cancellationToken);

        return Ok(item);
    }

    [HttpPost("reservations")]
    public async Task<ActionResult<StockReservationDto>> Reserve(
        [FromBody] ReserveStockRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await _reserveStockHandler.HandleAsync(
            new ReserveStockCommand(request),
            cancellationToken);

        return Created(
            $"/api/inventory/reservations/{reservation.Id}",
            reservation);
    }

    [HttpPost("reservations/{reservationId:guid}/commit")]
    public async Task<IActionResult> CommitReservation(
        Guid reservationId,
        CancellationToken cancellationToken)
    {
        await _commitReservationHandler.HandleAsync(
            new CommitReservationCommand(reservationId),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("reservations/{reservationId:guid}/release")]
    public async Task<IActionResult> ReleaseReservation(
        Guid reservationId,
        [FromBody] ReleaseReservationRequest? request,
        CancellationToken cancellationToken)
    {
        await _releaseReservationHandler.HandleAsync(
            new ReleaseReservationCommand(reservationId, request?.Reason),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("reservations/expire-stale")]
    public async Task<ActionResult<ExpireReservationsResultDto>> ExpireStaleReservations(
        CancellationToken cancellationToken)
    {
        var result = await _expireStaleReservationsHandler.HandleAsync(
            new ExpireStaleReservationsCommand(),
            cancellationToken);

        return Ok(result);
    }
}
