
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence.Configurations;

public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        // Primary Key
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .ValueGeneratedNever();

        // Properties
        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(product => product.Slug)
            .IsRequired()
            .HasMaxLength(220);

        builder.Property(product => product.Description)
            .HasMaxLength(4000);

        builder.Property(product => product.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(product => product.CreatedAtUtc)
            .IsRequired();

        builder.Property(product => product.UpdatedAtUtc)
            .IsRequired();

        // Indexes
        builder.HasIndex(product => product.Slug)
            .IsUnique();

        // Category Relationship
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(product => product.CategoryId)
            .HasConstraintName("FK_Products_Categories_CategoryId")
            .OnDelete(DeleteBehavior.Restrict);

        // Variants Relationship
        builder.HasMany(product => product.Variants)
            .WithOne()
            .HasForeignKey(variant => variant.ProductId)
            .HasConstraintName("FK_ProductVariants_Products_ProductId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(product => product.Variants)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Images Relationship
        builder.HasMany(product => product.Images)
            .WithOne()
            .HasForeignKey(image => image.ProductId)
            .HasConstraintName("FK_ProductImages_Products_ProductId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(product => product.Images)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
