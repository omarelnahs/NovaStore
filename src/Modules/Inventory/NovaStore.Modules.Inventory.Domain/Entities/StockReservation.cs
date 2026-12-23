using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.Domain.Entities;

public class StockReservation
{
    public Guid Id { get; private set; }

    public Guid StockItemId { get; private set; }

    public string ReferenceId { get; private set; } = string.Empty;

    public int Quantity { get; private set; }

    public ReservationStatus Status { get; private set; } = ReservationStatus.Active;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    private StockReservation()
    {
    }

    internal StockReservation(
        Guid stockItemId,
        string referenceId,
        int quantity,
        DateTime createdAtUtc,
        DateTime expiresAtUtc)
    {
        if (stockItemId == Guid.Empty)
            throw new ArgumentException("Stock item ID cannot be empty.", nameof(stockItemId));

        if (string.IsNullOrWhiteSpace(referenceId))
            throw new ArgumentException("Reference ID is required.", nameof(referenceId));

        var normalizedReference = referenceId.Trim();

        if (normalizedReference.Length > 100)
            throw new ArgumentException("Reference ID cannot exceed 100 characters.", nameof(referenceId));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Reservation quantity must be greater than zero.");

        if (expiresAtUtc <= createdAtUtc)
            throw new ArgumentException("Expiration time must be in the future.", nameof(expiresAtUtc));

        Id = Guid.NewGuid();
        StockItemId = stockItemId;
        ReferenceId = normalizedReference;
        Quantity = quantity;
        Status = ReservationStatus.Active;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public bool IsExpired(DateTime utcNow) =>
        Status == ReservationStatus.Active && ExpiresAtUtc <= utcNow;

    internal void MarkCommitted(DateTime utcNow)
    {
        Status = ReservationStatus.Committed;
        ResolvedAtUtc = utcNow;
    }

    internal void MarkReleased(DateTime utcNow)
    {
        Status = ReservationStatus.Released;
        ResolvedAtUtc = utcNow;
    }

    internal void MarkExpired(DateTime utcNow)
    {
        Status = ReservationStatus.Expired;
        ResolvedAtUtc = utcNow;
    }
}
