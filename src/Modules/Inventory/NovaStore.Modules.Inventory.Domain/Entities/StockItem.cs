using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.Domain.Entities;

public class StockItem
{
    private readonly List<StockReservation> _reservations = new();
    private readonly List<StockMovement> _movements = new();

    public Guid Id { get; private set; }

    public Guid ProductVariantId { get; private set; }

    public int QuantityOnHand { get; private set; }

    public int QuantityReserved { get; private set; }

    public int LowStockThreshold { get; private set; }

    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public int AvailableQuantity => QuantityOnHand - QuantityReserved;

    public bool IsInStock => AvailableQuantity > 0;

    public bool IsLowStock => LowStockThreshold > 0 && AvailableQuantity <= LowStockThreshold;

    public IReadOnlyCollection<StockReservation> Reservations => _reservations;

    public IReadOnlyCollection<StockMovement> Movements => _movements;

    private StockItem()
    {
    }

    public StockItem(
        Guid productVariantId,
        int initialQuantity = 0,
        int lowStockThreshold = 0)
    {
        if (productVariantId == Guid.Empty)
            throw new ArgumentException("Product variant ID cannot be empty.", nameof(productVariantId));

        if (initialQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialQuantity), "Initial quantity cannot be negative.");

        if (lowStockThreshold < 0)
            throw new ArgumentOutOfRangeException(nameof(lowStockThreshold), "Low stock threshold cannot be negative.");

        var now = DateTime.UtcNow;

        Id = Guid.NewGuid();
        ProductVariantId = productVariantId;
        QuantityOnHand = initialQuantity;
        QuantityReserved = 0;
        LowStockThreshold = lowStockThreshold;
        CreatedAtUtc = now;
        UpdatedAtUtc = now;

        if (initialQuantity > 0)
        {
            RecordMovement(
                StockMovementType.InitialStock,
                initialQuantity,
                referenceId: null,
                reason: "Initial stock",
                now);
        }
    }

    public void SetLowStockThreshold(int threshold)
    {
        if (threshold < 0)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Low stock threshold cannot be negative.");

        LowStockThreshold = threshold;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Restock(int quantity, string? reason = null)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Restock quantity must be greater than zero.");

        var now = DateTime.UtcNow;
        QuantityOnHand += quantity;
        UpdatedAtUtc = now;

        RecordMovement(
            StockMovementType.Restock,
            quantity,
            referenceId: null,
            reason ?? "Restocked",
            now);
    }

    public void AdjustStock(int newQuantityOnHand, string? reason = null)
    {
        if (newQuantityOnHand < 0)
            throw new ArgumentOutOfRangeException(nameof(newQuantityOnHand), "Quantity on hand cannot be negative.");

        if (newQuantityOnHand < QuantityReserved)
            throw new DomainException(
                $"Cannot adjust stock below reserved quantity. Reserved: {QuantityReserved}, Requested: {newQuantityOnHand}.");

        var now = DateTime.UtcNow;
        var delta = newQuantityOnHand - QuantityOnHand;

        QuantityOnHand = newQuantityOnHand;
        UpdatedAtUtc = now;

        RecordMovement(
            StockMovementType.Adjustment,
            delta,
            referenceId: null,
            reason ?? "Manual stock adjustment",
            now);
    }

    public void RestoreStock(int quantity, string referenceId, string? reason = null)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Restore quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(referenceId))
            throw new ArgumentException("Reference ID is required.", nameof(referenceId));

        var now = DateTime.UtcNow;
        QuantityOnHand += quantity;
        UpdatedAtUtc = now;

        RecordMovement(
            StockMovementType.OrderRestored,
            quantity,
            referenceId,
            reason ?? "Stock restored",
            now);
    }

    public StockReservation Reserve(
        string referenceId,
        int quantity,
        DateTime expiresAtUtc,
        DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(referenceId))
            throw new ArgumentException("Reference ID is required.", nameof(referenceId));

        var normalizedReference = referenceId.Trim();

        if (_reservations.Any(r =>
            r.Status == ReservationStatus.Active &&
            r.ReferenceId.Equals(normalizedReference, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException(
                $"An active reservation already exists for reference '{normalizedReference}'.");
        }

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Reservation quantity must be greater than zero.");

        if (expiresAtUtc <= utcNow)
            throw new ArgumentException("Expiration time must be in the future.", nameof(expiresAtUtc));

        if (AvailableQuantity < quantity)
            throw new DomainException(
                $"Insufficient available stock. Requested: {quantity}, Available: {AvailableQuantity}.");

        var reservation = new StockReservation(
            Id,
            normalizedReference,
            quantity,
            utcNow,
            expiresAtUtc);

        QuantityReserved += quantity;
        _reservations.Add(reservation);
        UpdatedAtUtc = utcNow;

        RecordMovement(
            StockMovementType.ReservationCreated,
            -quantity,
            normalizedReference,
            "Stock reserved",
            utcNow);

        return reservation;
    }

    public void CommitReservation(Guid reservationId, DateTime utcNow)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);

        if (reservation is null)
            throw new DomainException("Stock reservation was not found.");

        if (reservation.Status != ReservationStatus.Active)
            throw new DomainException(
                $"Cannot commit reservation in status '{reservation.Status}'.");

        if (reservation.IsExpired(utcNow))
            throw new DomainException("Cannot commit an expired reservation.");

        reservation.MarkCommitted(utcNow);
        QuantityReserved -= reservation.Quantity;
        QuantityOnHand -= reservation.Quantity;
        UpdatedAtUtc = utcNow;

        RecordMovement(
            StockMovementType.ReservationCommitted,
            -reservation.Quantity,
            reservation.ReferenceId,
            "Reservation committed",
            utcNow);
    }

    public void ReleaseReservation(
        Guid reservationId,
        DateTime utcNow,
        string? reason = null)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);

        if (reservation is null)
            throw new DomainException("Stock reservation was not found.");

        if (reservation.Status != ReservationStatus.Active)
            throw new DomainException(
                $"Cannot release reservation in status '{reservation.Status}'.");

        reservation.MarkReleased(utcNow);
        QuantityReserved -= reservation.Quantity;
        UpdatedAtUtc = utcNow;

        RecordMovement(
            StockMovementType.ReservationReleased,
            reservation.Quantity,
            reservation.ReferenceId,
            reason ?? "Reservation released",
            utcNow);
    }

    public int ExpireStaleReservations(DateTime utcNow)
    {
        var expiredReservations = _reservations
            .Where(r => r.IsExpired(utcNow))
            .ToList();

        foreach (var reservation in expiredReservations)
        {
            reservation.MarkExpired(utcNow);
            QuantityReserved -= reservation.Quantity;

            RecordMovement(
                StockMovementType.ReservationExpired,
                reservation.Quantity,
                reservation.ReferenceId,
                "Reservation expired",
                utcNow);
        }

        if (expiredReservations.Count > 0)
        {
            UpdatedAtUtc = utcNow;
        }

        return expiredReservations.Count;
    }

    private void RecordMovement(
        StockMovementType type,
        int quantity,
        string? referenceId,
        string? reason,
        DateTime createdAtUtc)
    {
        _movements.Add(new StockMovement(
            Id,
            type,
            quantity,
            QuantityOnHand,
            QuantityReserved,
            referenceId,
            reason,
            createdAtUtc));
    }
}
