using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Domain.Entities;
using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.UnitTests.Domain;

public sealed class StockItemTests
{
    [Fact]
    public void Constructor_ValidInputs_RecordsInitialStockMovement()
    {
        var variantId = Guid.NewGuid();
        var item = new StockItem(variantId, initialQuantity: 10, lowStockThreshold: 3);

        Assert.Equal(variantId, item.ProductVariantId);
        Assert.Equal(10, item.QuantityOnHand);
        Assert.Equal(0, item.QuantityReserved);
        Assert.Equal(10, item.AvailableQuantity);
        Assert.True(item.IsInStock);
        Assert.False(item.IsLowStock);
        Assert.Single(item.Movements);
        Assert.Equal(StockMovementType.InitialStock, item.Movements.First().Type);
    }

    [Fact]
    public void Constructor_InvalidInputs_Throws()
    {
        Assert.Throws<ArgumentException>(() => new StockItem(Guid.Empty, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StockItem(Guid.NewGuid(), -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StockItem(Guid.NewGuid(), 0, -1));
    }

    [Fact]
    public void RestockAndLowStockFlag_WorkCorrectly()
    {
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 2, lowStockThreshold: 5);
        Assert.True(item.IsLowStock);

        item.Restock(4, "Supplier delivery");
        Assert.Equal(6, item.QuantityOnHand);
        Assert.Equal(6, item.AvailableQuantity);
        Assert.False(item.IsLowStock);
    }

    [Fact]
    public void AdjustStock_BelowReserved_ThrowsDomainException()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 5);
        item.Reserve("CHK-1", 4, now.AddMinutes(15), now);

        Assert.Throws<DomainException>(() => item.AdjustStock(3));
        Assert.Equal(5, item.QuantityOnHand);

        item.AdjustStock(4, "Cycle count");
        Assert.Equal(4, item.QuantityOnHand);
        Assert.Equal(0, item.AvailableQuantity);
        Assert.False(item.IsInStock);
    }

    [Fact]
    public void Reserve_StrictOutOfStockAndDuplicateActiveReference_ThrowDomainException()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 5);

        item.Reserve("ORDER-1", 3, now.AddMinutes(15), now);
        Assert.Equal(2, item.AvailableQuantity);

        Assert.Throws<DomainException>(() =>
            item.Reserve("ORDER-2", 3, now.AddMinutes(15), now));

        Assert.Throws<DomainException>(() =>
            item.Reserve("order-1", 1, now.AddMinutes(15), now));
    }

    [Fact]
    public void CommitReservation_DeductsOnHandAndReserved()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 10);
        var reservation = item.Reserve("CHK-1", 4, now.AddMinutes(15), now);

        item.CommitReservation(reservation.Id, now.AddMinutes(1));

        Assert.Equal(ReservationStatus.Committed, reservation.Status);
        Assert.Equal(6, item.QuantityOnHand);
        Assert.Equal(0, item.QuantityReserved);
        Assert.Equal(6, item.AvailableQuantity);
        Assert.Throws<DomainException>(() => item.CommitReservation(reservation.Id, now.AddMinutes(2)));
    }

    [Fact]
    public void CommitReservation_WhenExpired_ThrowsDomainException()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 10);
        var reservation = item.Reserve("CHK-1", 2, now.AddMinutes(5), now);

        Assert.Throws<DomainException>(() => item.CommitReservation(reservation.Id, now.AddMinutes(5)));
    }

    [Fact]
    public void ReleaseReservation_RestoresAvailableQuantity()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 5);
        var reservation = item.Reserve("CHK-1", 3, now.AddMinutes(15), now);

        item.ReleaseReservation(reservation.Id, now.AddMinutes(2), "User abandoned checkout");

        Assert.Equal(ReservationStatus.Released, reservation.Status);
        Assert.Equal(5, item.QuantityOnHand);
        Assert.Equal(0, item.QuantityReserved);
        Assert.Equal(5, item.AvailableQuantity);
    }

    [Fact]
    public void ExpireStaleReservations_ExpiresOnlyPastDueReservations()
    {
        var now = DateTime.UtcNow;
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 10);
        var oldRes = item.Reserve("OLD", 3, now.AddMinutes(5), now);
        var activeRes = item.Reserve("NEW", 2, now.AddMinutes(20), now);

        var count = item.ExpireStaleReservations(now.AddMinutes(10));

        Assert.Equal(1, count);
        Assert.Equal(ReservationStatus.Expired, oldRes.Status);
        Assert.Equal(ReservationStatus.Active, activeRes.Status);
        Assert.Equal(2, item.QuantityReserved);
        Assert.Equal(8, item.AvailableQuantity);
    }

    [Fact]
    public void RestoreStock_IncreasesOnHandAndRecordsMovement()
    {
        var item = new StockItem(Guid.NewGuid(), initialQuantity: 2);
        item.RestoreStock(3, "ORD-100", "Order cancelled");

        Assert.Equal(5, item.QuantityOnHand);
        Assert.Equal(StockMovementType.OrderRestored, item.Movements.Last().Type);
        Assert.Equal("ORD-100", item.Movements.Last().ReferenceId);
    }
}
