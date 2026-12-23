
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration
    : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable(
            "ProductVariants",
            table =>
            {
                table.HasCheckConstraint(
                    "CK_ProductVariants_Price",
                    "[Price] >= 0");
                table.HasCheckConstraint(
                    "CK_ProductVariants_CompareAtPrice",
                    "[CompareAtPrice] IS NULL OR [CompareAtPrice] > [Price]");
            });

        // Primary Key
        builder.HasKey(variant => variant.Id);

        builder.Property(variant => variant.Id)
            .ValueGeneratedNever();

        // Properties
        builder.Property(variant => variant.SKU)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(variant => variant.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(variant => variant.CompareAtPrice)
            .HasPrecision(18, 2);

        builder.Property(variant => variant.IsActive)
            .IsRequired();

        // Indexes
        builder.HasIndex(variant => variant.SKU)
            .IsUnique();

        // Options Relationship
        builder.HasMany(variant => variant.Options)
            .WithOne()
            .HasForeignKey(option => option.ProductVariantId)
            .HasConstraintName("FK_ProductVariantOptions_ProductVariants_ProductVariantId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(variant => variant.Options)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
