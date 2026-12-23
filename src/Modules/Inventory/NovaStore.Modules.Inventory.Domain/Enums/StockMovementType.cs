namespace NovaStore.Modules.Inventory.Domain.Enums;

public enum StockMovementType
{
    InitialStock = 0,
    Restock = 1,
    Adjustment = 2,
    ReservationCreated = 3,
    ReservationCommitted = 4,
    ReservationReleased = 5,
    ReservationExpired = 6,
    OrderRestored = 7
}
