using NovaStore.Modules.Inventory.Domain.Enums;

namespace NovaStore.Modules.Inventory.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }

    public Guid StockItemId { get; private set; }

    public StockMovementType Type { get; private set; }

    public int Quantity { get; private set; }

    public int QuantityOnHandAfter { get; private set; }

    public int QuantityReservedAfter { get; private set; }

    public string? ReferenceId { get; private set; }

    public string? Reason { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private StockMovement()
    {
    }

    internal StockMovement(
        Guid stockItemId,
        StockMovementType type,
        int quantity,
        int quantityOnHandAfter,
        int quantityReservedAfter,
        string? referenceId,
        string? reason,
        DateTime createdAtUtc)
    {
        var normalizedReference = string.IsNullOrWhiteSpace(referenceId)
            ? null
            : referenceId.Trim();

        if (normalizedReference?.Length > 100)
            throw new ArgumentException("Reference ID cannot exceed 100 characters.", nameof(referenceId));

        var normalizedReason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        if (normalizedReason?.Length > 500)
            throw new ArgumentException("Reason cannot exceed 500 characters.", nameof(reason));

        Id = Guid.NewGuid();
        StockItemId = stockItemId;
        Type = type;
        Quantity = quantity;
        QuantityOnHandAfter = quantityOnHandAfter;
        QuantityReservedAfter = quantityReservedAfter;
        ReferenceId = normalizedReference;
        Reason = normalizedReason;
        CreatedAtUtc = createdAtUtc;
    }
}
