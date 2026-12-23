
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Configurations;

public class ProductVariantOptionConfiguration
    : IEntityTypeConfiguration<ProductVariantOption>
{
    public void Configure(
        EntityTypeBuilder<ProductVariantOption> builder)
    {
        builder.ToTable("ProductVariantOptions");

        // Primary Key
        builder.HasKey(option => option.Id);

        builder.Property(option => option.Id)
            .ValueGeneratedNever();

        // Properties
        builder.Property(option => option.Name)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(option => option.Value)
            .IsRequired()
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(option => new
            {
                option.ProductVariantId,
                option.Name
            })
            .IsUnique()
            .HasDatabaseName("IX_ProductVariantOptions_ProductVariantId_Name");
    }
}
