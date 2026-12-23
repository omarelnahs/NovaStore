using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.UnitTests.Domain;

public sealed class CategoryTests
{
    [Fact]
    public void Constructor_NormalizesNameSlugAndDescription()
    {
        var category = new Category("  Electronics  ", "  ELECTRONICS-MAIN  ", "  Devices  ");

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Electronics", category.Name);
        Assert.Equal("electronics-main", category.Slug);
        Assert.Equal("Devices", category.Description);
        Assert.True(category.IsActive);
    }

    [Fact]
    public void SetDescription_Whitespace_SetsNull()
    {
        var category = new Category("Books", "books", "   ");

        Assert.Null(category.Description);
    }

    [Fact]
    public void SetName_ExceedingMaxLength_ThrowsArgumentException()
    {
        var category = new Category("Books", "books");
        var tooLong = new string('a', 151);

        Assert.Throws<ArgumentException>(() => category.SetName(tooLong));
    }

    [Fact]
    public void SetSlug_ExceedingMaxLength_ThrowsArgumentException()
    {
        var category = new Category("Books", "books");
        var tooLong = new string('a', 181);

        Assert.Throws<ArgumentException>(() => category.SetSlug(tooLong));
    }

    [Fact]
    public void SetDescription_ExceedingMaxLength_ThrowsArgumentException()
    {
        var category = new Category("Books", "books");
        var tooLong = new string('a', 1001);

        Assert.Throws<ArgumentException>(() => category.SetDescription(tooLong));
    }

    [Fact]
    public void SetParentCategoryId_EmptyGuid_ThrowsArgumentException()
    {
        var category = new Category("Books", "books");

        Assert.Throws<ArgumentException>(() => category.SetParentCategoryId(Guid.Empty));
    }

    [Fact]
    public void SetParentCategoryId_Self_ThrowsDomainException()
    {
        var category = new Category("Books", "books");

        Assert.Throws<DomainException>(() => category.SetParentCategoryId(category.Id));
    }

    [Fact]
    public void DeactivateAndActivate_UpdatesIsActive()
    {
        var category = new Category("Books", "books");

        category.Deactivate();
        Assert.False(category.IsActive);

        category.Activate();
        Assert.True(category.IsActive);
    }
}
