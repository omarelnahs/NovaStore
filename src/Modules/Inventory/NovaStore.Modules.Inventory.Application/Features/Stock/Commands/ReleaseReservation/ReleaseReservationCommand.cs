namespace NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReleaseReservation;

public sealed record ReleaseReservationCommand(
    Guid ReservationId,
    string? Reason = null
);
