using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Application.DTOs.Stock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.AdjustStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.CommitReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ExpireStaleReservations;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.InitializeStockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReleaseReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReserveStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestoreStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockItems;
using NovaStore.Modules.Inventory.Domain.Entities;
using NovaStore.Modules.Inventory.Domain.Enums;
using NovaStore.Modules.Inventory.UnitTests.Fakes;

namespace NovaStore.Modules.Inventory.UnitTests.Application;

public sealed class InventoryHandlersTests
{
    [Fact]
    public async Task InitializeStockItem_ValidAndFailureCases()
    {
        var repo = new FakeStockItemRepository();
        var checker = new FakeVariantExistenceChecker();
        var uow = new FakeInventoryUnitOfWork();
        var handler = new InitializeStockItemHandler(repo, checker, uow);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new InitializeStockItemCommand(new InitializeStockItemRequest(Guid.Empty))));

        var missingVariantId = Guid.NewGuid();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new InitializeStockItemCommand(new InitializeStockItemRequest(missingVariantId))));

        var variantId = Guid.NewGuid();
        checker.ExistingVariantIds.Add(variantId);

        var created = await handler.HandleAsync(
            new InitializeStockItemCommand(new InitializeStockItemRequest(variantId, 15, 5)));

        Assert.Equal(15, created.QuantityOnHand);
        Assert.Equal(15, created.AvailableQuantity);
        Assert.Equal(1, uow.SaveChangesCalls);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new InitializeStockItemCommand(new InitializeStockItemRequest(variantId, 10))));
    }

    [Fact]
    public async Task ReserveCommitAndRelease_HappyAndFailurePaths()
    {
        var repo = new FakeStockItemRepository();
        var uow = new FakeInventoryUnitOfWork();
        var variantId = Guid.NewGuid();
        repo.Items.Add(new StockItem(variantId, initialQuantity: 5));

        var reserve = new ReserveStockHandler(repo, uow);
        var commit = new CommitReservationHandler(repo, uow);
        var release = new ReleaseReservationHandler(repo, uow);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            reserve.HandleAsync(new ReserveStockCommand(
                new ReserveStockRequest(Guid.NewGuid(), "REF-1", 1))));

        var r1 = await reserve.HandleAsync(new ReserveStockCommand(
            new ReserveStockRequest(variantId, "CHK-1", 3, TtlMinutes: 15)));

        Assert.Equal(ReservationStatus.Active, r1.Status);
        Assert.Equal(2, repo.Items[0].AvailableQuantity);

        await Assert.ThrowsAsync<DomainException>(() =>
            reserve.HandleAsync(new ReserveStockCommand(
                new ReserveStockRequest(variantId, "CHK-2", 3, TtlMinutes: 15))));

        await release.HandleAsync(new ReleaseReservationCommand(r1.Id, "Cancelled"));
        Assert.Equal(5, repo.Items[0].AvailableQuantity);

        var r2 = await reserve.HandleAsync(new ReserveStockCommand(
            new ReserveStockRequest(variantId, "CHK-2", 4, TtlMinutes: 15)));

        await commit.HandleAsync(new CommitReservationCommand(r2.Id));
        Assert.Equal(1, repo.Items[0].QuantityOnHand);
        Assert.Equal(0, repo.Items[0].QuantityReserved);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            commit.HandleAsync(new CommitReservationCommand(Guid.NewGuid())));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            release.HandleAsync(new ReleaseReservationCommand(Guid.NewGuid())));
    }

    [Fact]
    public async Task ReserveStock_ExpiresStaleHoldBeforeCheckingAvailability()
    {
        var repo = new FakeStockItemRepository();
        var uow = new FakeInventoryUnitOfWork();
        var variantId = Guid.NewGuid();
        var item = new StockItem(variantId, initialQuantity: 3);
        var pastNow = DateTime.UtcNow.AddMinutes(-30);
        item.Reserve("STALE-CHK", 3, pastNow.AddMinutes(5), pastNow);
        repo.Items.Add(item);

        var reserve = new ReserveStockHandler(repo, uow);

        var newReservation = await reserve.HandleAsync(new ReserveStockCommand(
            new ReserveStockRequest(variantId, "NEW-CHK", 3, TtlMinutes: 15)));

        Assert.Equal(ReservationStatus.Active, newReservation.Status);
        Assert.Equal(3, item.QuantityReserved);
        Assert.Equal(0, item.AvailableQuantity);
        Assert.Contains(item.Reservations, r => r.ReferenceId == "STALE-CHK" && r.Status == ReservationStatus.Expired);
    }

    [Fact]
    public async Task ExpireStaleReservations_SweepsAllItems()
    {
        var repo = new FakeStockItemRepository();
        var uow = new FakeInventoryUnitOfWork();
        var pastNow = DateTime.UtcNow.AddMinutes(-30);

        var item1 = new StockItem(Guid.NewGuid(), initialQuantity: 5);
        item1.Reserve("A", 2, pastNow.AddMinutes(10), pastNow);
        var item2 = new StockItem(Guid.NewGuid(), initialQuantity: 5);
        item2.Reserve("B", 1, DateTime.UtcNow.AddMinutes(30), DateTime.UtcNow);
        repo.Items.AddRange([item1, item2]);

        var handler = new ExpireStaleReservationsHandler(repo, uow);
        var result = await handler.HandleAsync(new ExpireStaleReservationsCommand());

        Assert.Equal(1, result.ExpiredCount);
        Assert.Equal(1, uow.SaveChangesCalls);
        Assert.Equal(5, item1.AvailableQuantity);
        Assert.Equal(4, item2.AvailableQuantity);
    }

    [Fact]
    public async Task RestockAdjustAndRestore_UpdateStock()
    {
        var repo = new FakeStockItemRepository();
        var uow = new FakeInventoryUnitOfWork();
        var variantId = Guid.NewGuid();
        repo.Items.Add(new StockItem(variantId, initialQuantity: 5, lowStockThreshold: 2));

        var restock = new RestockItemHandler(repo, uow);
        var adjust = new AdjustStockHandler(repo, uow);
        var restore = new RestoreStockHandler(repo, uow);

        var afterRestock = await restock.HandleAsync(new RestockItemCommand(variantId, new RestockRequest(5)));
        Assert.Equal(10, afterRestock.QuantityOnHand);

        var afterAdjust = await adjust.HandleAsync(
            new AdjustStockCommand(variantId, new AdjustStockRequest(4, LowStockThreshold: 5, Reason: "Audit")));
        Assert.Equal(4, afterAdjust.QuantityOnHand);
        Assert.Equal(5, afterAdjust.LowStockThreshold);
        Assert.True(afterAdjust.IsLowStock);

        var afterRestore = await restore.HandleAsync(
            new RestoreStockCommand(variantId, new RestoreStockRequest(3, "ORD-9", "Cancelled")));
        Assert.Equal(7, afterRestore.QuantityOnHand);
        Assert.False(afterRestore.IsLowStock);
    }

    [Fact]
    public async Task GetStockItems_FiltersPaginatesAndValidates()
    {
        var repo = new FakeStockItemRepository();
        repo.Items.Add(new StockItem(Guid.NewGuid(), initialQuantity: 0, lowStockThreshold: 2));
        repo.Items.Add(new StockItem(Guid.NewGuid(), initialQuantity: 2, lowStockThreshold: 5));
        repo.Items.Add(new StockItem(Guid.NewGuid(), initialQuantity: 20, lowStockThreshold: 5));

        var handler = new GetStockItemsHandler(repo);

        var inStock = await handler.HandleAsync(new GetStockItemsQuery(InStockOnly: true));
        Assert.Equal(2, inStock.TotalCount);

        var lowStock = await handler.HandleAsync(new GetStockItemsQuery(LowStockOnly: true));
        Assert.Equal(2, lowStock.TotalCount);

        var page1 = await handler.HandleAsync(new GetStockItemsQuery(Page: 1, PageSize: 2));
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.True(page1.HasNextPage);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetStockItemsQuery(Page: 0)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetStockItemsQuery(PageSize: 101)));
    }
}
