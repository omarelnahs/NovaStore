using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
    public void Configure(EntityTypeBuilder<StockReservation> builder)
    {
        builder.ToTable(
            "StockReservations",
            table =>
            {
                table.HasCheckConstraint(
                    "CK_StockReservations_Quantity",
                    "[Quantity] > 0");
            });

        builder.HasKey(reservation => reservation.Id);

        builder.Property(reservation => reservation.Id)
            .ValueGeneratedNever();

        builder.Property(reservation => reservation.StockItemId)
            .IsRequired();

        builder.Property(reservation => reservation.ReferenceId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(reservation => reservation.Quantity)
            .IsRequired();

        builder.Property(reservation => reservation.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(reservation => reservation.CreatedAtUtc)
            .IsRequired();

        builder.Property(reservation => reservation.ExpiresAtUtc)
            .IsRequired();

        builder.Property(reservation => reservation.ResolvedAtUtc);

        builder.HasIndex(reservation => new { reservation.Status, reservation.ExpiresAtUtc })
            .HasDatabaseName("IX_StockReservations_Status_ExpiresAtUtc");

        builder.HasIndex(reservation => new { reservation.StockItemId, reservation.ReferenceId })
            .IsUnique()
            .HasFilter("[Status] = 0")
            .HasDatabaseName("UX_StockReservations_StockItemId_ReferenceId_Active");
    }
}
