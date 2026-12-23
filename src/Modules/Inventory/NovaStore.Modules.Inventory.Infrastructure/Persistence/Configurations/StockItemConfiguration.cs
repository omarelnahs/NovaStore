using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Inventory.Domain.Entities;

namespace NovaStore.Modules.Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable(
            "StockItems",
            table =>
            {
                table.HasCheckConstraint(
                    "CK_StockItems_QuantityOnHand",
                    "[QuantityOnHand] >= 0");
                table.HasCheckConstraint(
                    "CK_StockItems_QuantityReserved",
                    "[QuantityReserved] >= 0 AND [QuantityReserved] <= [QuantityOnHand]");
                table.HasCheckConstraint(
                    "CK_StockItems_LowStockThreshold",
                    "[LowStockThreshold] >= 0");
            });

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .ValueGeneratedNever();

        builder.Property(item => item.ProductVariantId)
            .IsRequired();

        builder.HasIndex(item => item.ProductVariantId)
            .IsUnique()
            .HasDatabaseName("UX_StockItems_ProductVariantId");

        builder.Property(item => item.QuantityOnHand)
            .IsRequired();

        builder.Property(item => item.QuantityReserved)
            .IsRequired();

        builder.Property(item => item.LowStockThreshold)
            .IsRequired();

        builder.Property(item => item.RowVersion)
            .IsRowVersion()
            .IsRequired();

        builder.Property(item => item.CreatedAtUtc)
            .IsRequired();

        builder.Property(item => item.UpdatedAtUtc)
            .IsRequired();

        builder.Ignore(item => item.AvailableQuantity);
        builder.Ignore(item => item.IsInStock);
        builder.Ignore(item => item.IsLowStock);

        builder.HasMany(item => item.Reservations)
            .WithOne()
            .HasForeignKey(reservation => reservation.StockItemId)
            .HasConstraintName("FK_StockReservations_StockItems_StockItemId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(item => item.Reservations)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(item => item.Movements)
            .WithOne()
            .HasForeignKey(movement => movement.StockItemId)
            .HasConstraintName("FK_StockMovements_StockItems_StockItemId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(item => item.Movements)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
