
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration
    : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable(
            "ProductImages",
            table =>
            {
                table.HasCheckConstraint(
                    "CK_ProductImages_SortOrder",
                    "[SortOrder] >= 0");
            });

        // Primary Key
        builder.HasKey(image => image.Id);

        builder.Property(image => image.Id)
            .ValueGeneratedNever();

        // Properties
        builder.Property(image => image.ImageUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(image => image.SortOrder)
            .IsRequired();

        builder.Property(image => image.IsPrimary)
            .IsRequired();

        // Indexes
        builder.HasIndex(image => new
            {
                image.ProductId,
                image.SortOrder
            })
            .HasDatabaseName("IX_ProductImages_ProductId_SortOrder");

        builder.HasIndex(image => image.ProductId)
            .IsUnique()
            .HasFilter("[IsPrimary] = 1")
            .HasDatabaseName("UX_ProductImages_ProductId_Primary");
    }
}
