using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.UnitTests.Domain;

public sealed class ProductVariantTests
{
    [Fact]
    public void Constructor_NormalizesSkuAndSetsPricing()
    {
        var variant = new ProductVariant("  sku-001  ", 100m, 150m);

        Assert.NotEqual(Guid.Empty, variant.Id);
        Assert.Equal("SKU-001", variant.SKU);
        Assert.Equal(100m, variant.Price);
        Assert.Equal(150m, variant.CompareAtPrice);
        Assert.True(variant.IsActive);
    }

    [Fact]
    public void Constructor_NegativePrice_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductVariant("SKU-1", -1m));
    }

    [Fact]
    public void SetSKU_ExceedingMaxLength_ThrowsArgumentException()
    {
        var variant = new ProductVariant("SKU-1", 50m);
        var tooLong = new string('A', 81);

        Assert.Throws<ArgumentException>(() => variant.SetSKU(tooLong));
    }

    [Theory]
    [InlineData(100, 100)]
    [InlineData(100, 90)]
    public void Constructor_CompareAtPriceNotGreaterThanPrice_ThrowsDomainException(
        decimal price,
        decimal compareAtPrice)
    {
        Assert.Throws<DomainException>(() => new ProductVariant("SKU-1", price, compareAtPrice));
    }

    [Fact]
    public void SetPrice_GreaterOrEqualToCompareAtPrice_ThrowsDomainException()
    {
        var variant = new ProductVariant("SKU-1", 100m, 150m);

        Assert.Throws<DomainException>(() => variant.SetPrice(150m));
        Assert.Throws<DomainException>(() => variant.SetPrice(200m));
    }

    [Fact]
    public void SetCompareAtPrice_LessOrEqualToPrice_ThrowsDomainException()
    {
        var variant = new ProductVariant("SKU-1", 100m);

        Assert.Throws<DomainException>(() => variant.SetCompareAtPrice(100m));
        Assert.Throws<DomainException>(() => variant.SetCompareAtPrice(80m));
    }

    [Fact]
    public void AddOption_DuplicateNameCaseInsensitive_ThrowsDomainException()
    {
        var variant = new ProductVariant("SKU-1", 100m);
        variant.AddOption("Color", "Black");

        Assert.Throws<DomainException>(() => variant.AddOption("color", "White"));
    }

    [Fact]
    public void ReplaceOptions_UpdatesInPlaceAddsNewAndRemovesMissing()
    {
        var variant = new ProductVariant("SKU-1", 100m);
        variant.AddOption("Color", "Black");
        variant.AddOption("Size", "M");
        var originalColorId = variant.Options.First(o => o.Name == "Color").Id;

        variant.ReplaceOptions(
        [
            ("color", "Red"),
            ("Material", "Cotton")
        ]);

        Assert.Equal(2, variant.Options.Count);

        var updatedColor = variant.Options.Single(o => o.Name.Equals("color", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(originalColorId, updatedColor.Id);
        Assert.Equal("Red", updatedColor.Value);
        Assert.Contains(variant.Options, o => o.Name == "Material" && o.Value == "Cotton");
        Assert.DoesNotContain(variant.Options, o => o.Name == "Size");
    }

    [Fact]
    public void ReplaceOptions_DuplicateIncomingNames_ThrowsDomainException()
    {
        var variant = new ProductVariant("SKU-1", 100m);

        Assert.Throws<DomainException>(() => variant.ReplaceOptions(
        [
            ("Color", "Black"),
            ("color", "White")
        ]));
    }
}
