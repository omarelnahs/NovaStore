using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Domain.Enums;
using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.UnitTests.Domain;

public sealed class ProductTests
{
    private static Product CreateProduct() =>
        new(Guid.NewGuid(), "Phone", "phone", "Smartphone");

    [Fact]
    public void Constructor_StartsAsDraft()
    {
        var product = CreateProduct();

        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.Equal("Phone", product.Name);
        Assert.Equal("phone", product.Slug);
    }

    [Fact]
    public void Activate_WithoutActiveVariant_ThrowsDomainException()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() => product.Activate());
    }

    [Fact]
    public void StatusTransitions_AllowFreeTransitionsAmongDraftActiveAndArchived()
    {
        var product = CreateProduct();
        product.AddVariant(new ProductVariant("SKU-1", 100m));

        product.Activate();
        Assert.Equal(ProductStatus.Active, product.Status);

        product.Archive();
        Assert.Equal(ProductStatus.Archived, product.Status);

        product.MoveToDraft();
        Assert.Equal(ProductStatus.Draft, product.Status);

        product.Activate();
        Assert.Equal(ProductStatus.Active, product.Status);
    }

    [Fact]
    public void AddVariant_DuplicateSku_ThrowsDomainException()
    {
        var product = CreateProduct();
        product.AddVariant(new ProductVariant("SKU-1", 100m));

        Assert.Throws<DomainException>(() =>
            product.AddVariant(new ProductVariant("sku-1", 120m)));
    }

    [Fact]
    public void UpdateVariant_ValidData_UpdatesVariant()
    {
        var product = CreateProduct();
        var variant = new ProductVariant("SKU-1", 100m);
        product.AddVariant(variant);

        product.UpdateVariant(variant.Id, "sku-2", 80m, 120m, [("Color", "Blue")]);

        Assert.Equal("SKU-2", variant.SKU);
        Assert.Equal(80m, variant.Price);
        Assert.Equal(120m, variant.CompareAtPrice);
        Assert.Single(variant.Options);
    }

    [Fact]
    public void DeactivateVariant_LastActiveOnActiveProduct_ThrowsDomainException()
    {
        var product = CreateProduct();
        var variant = new ProductVariant("SKU-1", 100m);
        product.AddVariant(variant);
        product.Activate();

        Assert.Throws<DomainException>(() => product.DeactivateVariant(variant.Id));
        Assert.True(variant.IsActive);
    }

    [Fact]
    public void RemoveVariant_LastActiveOnActiveProduct_ThrowsDomainException()
    {
        var product = CreateProduct();
        var variant = new ProductVariant("SKU-1", 100m);
        product.AddVariant(variant);
        product.Activate();

        Assert.Throws<DomainException>(() => product.RemoveVariant(variant.Id));
        Assert.Single(product.Variants);
    }

    [Fact]
    public void DeactivateAndRemoveVariant_AllowedOnDraftOrWhenMultipleActive()
    {
        var product = CreateProduct();
        var v1 = new ProductVariant("SKU-1", 100m);
        var v2 = new ProductVariant("SKU-2", 120m);
        product.AddVariant(v1);
        product.AddVariant(v2);
        product.Activate();

        product.DeactivateVariant(v1.Id);
        Assert.False(v1.IsActive);

        product.MoveToDraft();
        product.DeactivateVariant(v2.Id);
        product.RemoveVariant(v2.Id);
        Assert.Single(product.Variants);
    }

    [Fact]
    public void ImageOperations_MaintainSinglePrimaryFlag()
    {
        var product = CreateProduct();
        var img1 = new ProductImage("https://cdn.example.com/1.jpg", 0);
        img1.SetPrimary(true);
        var img2 = new ProductImage("https://cdn.example.com/2.jpg", 1);

        product.AddImage(img1);
        product.AddImage(img2);

        Assert.True(img1.IsPrimary);
        Assert.False(img2.IsPrimary);

        product.SetPrimaryImage(img2.Id);
        Assert.False(img1.IsPrimary);
        Assert.True(img2.IsPrimary);

        product.UpdateImage(img1.Id, "https://cdn.example.com/1-new.jpg", 2, true);
        Assert.True(img1.IsPrimary);
        Assert.False(img2.IsPrimary);
        Assert.Equal("https://cdn.example.com/1-new.jpg", img1.ImageUrl);
        Assert.Equal(2, img1.SortOrder);

        var hadPrimary = product.ClearPrimaryImage();
        Assert.True(hadPrimary);
        Assert.False(img1.IsPrimary);
        Assert.False(product.ClearPrimaryImage());

        product.RemoveImage(img1.Id);
        Assert.Single(product.Images);
    }
}
