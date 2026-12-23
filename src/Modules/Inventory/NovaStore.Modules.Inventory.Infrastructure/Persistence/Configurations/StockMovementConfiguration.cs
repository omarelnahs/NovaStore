using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(movement => movement.Id);

        builder.Property(movement => movement.Id)
            .ValueGeneratedNever();

        builder.Property(movement => movement.StockItemId)
            .IsRequired();

        builder.Property(movement => movement.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(movement => movement.Quantity)
            .IsRequired();

        builder.Property(movement => movement.QuantityOnHandAfter)
            .IsRequired();

        builder.Property(movement => movement.QuantityReservedAfter)
            .IsRequired();

        builder.Property(movement => movement.ReferenceId)
            .HasMaxLength(100);

        builder.Property(movement => movement.Reason)
            .HasMaxLength(500);

        builder.Property(movement => movement.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(movement => new { movement.StockItemId, movement.CreatedAtUtc })
            .HasDatabaseName("IX_StockMovements_StockItemId_CreatedAtUtc");
    }
}
