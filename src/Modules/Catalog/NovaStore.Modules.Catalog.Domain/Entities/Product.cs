
using NovaStore.Modules.Catalog.Domain.Enums;
using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.Domain.Entities;

public class Product
{
    private readonly List<ProductVariant> _variants = new();
    private readonly List<ProductImage> _images = new();

    public Guid Id { get; private set; }

    public Guid CategoryId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public ProductStatus Status { get; private set; } = ProductStatus.Draft;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<ProductVariant> Variants => _variants;

    public IReadOnlyCollection<ProductImage> Images => _images;

    private Product()
    {
    }

    public Product(
        Guid categoryId,
        string name,
        string slug,
        string? description = null)
    {
        Id = Guid.NewGuid();

        SetCategoryId(categoryId);
        SetName(name);
        SetSlug(slug);
        SetDescription(description);

        Status = ProductStatus.Draft;

        var now = DateTime.UtcNow;

        CreatedAtUtc = now;
        UpdatedAtUtc = now;
    }

    public void SetCategoryId(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(categoryId));

        CategoryId = categoryId;
        UpdateTimestamp();
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Product name is required.",
                nameof(name));

        var normalizedName = name.Trim();

        if (normalizedName.Length > 200)
            throw new ArgumentException(
                "Product name cannot exceed 200 characters.",
                nameof(name));

        Name = normalizedName;
        UpdateTimestamp();
    }

    public void SetSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException(
                "Product slug is required.",
                nameof(slug));

        var normalizedSlug = slug.Trim().ToLowerInvariant();

        if (normalizedSlug.Length > 220)
            throw new ArgumentException(
                "Product slug cannot exceed 220 characters.",
                nameof(slug));

        Slug = normalizedSlug;
        UpdateTimestamp();
    }

    public void SetDescription(string? description)
    {
        var normalizedDescription = description?.Trim();

        if (normalizedDescription?.Length > 4000)
            throw new ArgumentException(
                "Product description cannot exceed 4000 characters.",
                nameof(description));

        Description = string.IsNullOrEmpty(normalizedDescription)
            ? null
            : normalizedDescription;

        UpdateTimestamp();
    }

    public void AddVariant(ProductVariant variant)
    {
        ArgumentNullException.ThrowIfNull(variant);

        if (_variants.Any(existing =>
            existing.SKU.Equals(
                variant.SKU,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException(
                $"Variant with SKU '{variant.SKU}' already exists.");
        }

        if (variant.ProductId != Guid.Empty &&
            variant.ProductId != Id)
        {
            throw new DomainException(
                "This variant already belongs to another product.");
        }

        variant.SetProductId(Id);

        _variants.Add(variant);

        UpdateTimestamp();
    }

    public void AddImage(ProductImage image)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (_images.Any(existing => existing.Id == image.Id))
            throw new DomainException(
                "This image has already been added to the product.");

        if (image.ProductId != Guid.Empty &&
            image.ProductId != Id)
        {
            throw new DomainException(
                "This image already belongs to another product.");
        }

        image.SetProductId(Id);

        if (image.IsPrimary)
        {
            foreach (var existingImage in _images)
            {
                existingImage.SetPrimary(false);
            }
        }

        _images.Add(image);

        UpdateTimestamp();
    }

    public void Activate()
    {
        if (!_variants.Any(variant => variant.IsActive))
            throw new DomainException(
                "A product must have at least one active variant.");

        Status = ProductStatus.Active;

        UpdateTimestamp();
    }

    public void MoveToDraft()
    {
        Status = ProductStatus.Draft;

        UpdateTimestamp();
    }

    public void Archive()
    {
        Status = ProductStatus.Archived;

        UpdateTimestamp();
    }

    public void UpdateVariant(
        Guid variantId,
        string sku,
        decimal price,
        decimal? compareAtPrice,
        IEnumerable<(string Name, string Value)> options)
    {
        var variant = _variants.FirstOrDefault(existing => existing.Id == variantId);

        if (variant is null)
            throw new DomainException("Product variant was not found.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.", nameof(sku));

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (_variants.Any(existing =>
            existing.Id != variantId &&
            existing.SKU.Equals(normalizedSku, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException(
                $"Variant with SKU '{normalizedSku}' already exists.");
        }

        variant.SetSKU(sku);
        variant.SetPricing(price, compareAtPrice);
        variant.ReplaceOptions(options);

        UpdateTimestamp();
    }

    public void ActivateVariant(Guid variantId)
    {
        var variant = _variants.FirstOrDefault(existing => existing.Id == variantId);

        if (variant is null)
            throw new DomainException("Product variant was not found.");

        variant.Activate();

        UpdateTimestamp();
    }

    public void DeactivateVariant(Guid variantId)
    {
        var variant = _variants.FirstOrDefault(existing => existing.Id == variantId);

        if (variant is null)
            throw new DomainException("Product variant was not found.");

        if (variant.IsActive &&
            Status == ProductStatus.Active &&
            _variants.Count(existing => existing.IsActive) <= 1)
        {
            throw new DomainException(
                "Cannot deactivate the last active variant of an active product.");
        }

        variant.Deactivate();

        UpdateTimestamp();
    }

    public void RemoveVariant(Guid variantId)
    {
        var variant = _variants.FirstOrDefault(existing => existing.Id == variantId);

        if (variant is null)
            throw new DomainException("Product variant was not found.");

        if (variant.IsActive &&
            Status == ProductStatus.Active &&
            _variants.Count(existing => existing.IsActive) <= 1)
        {
            throw new DomainException(
                "Cannot remove the last active variant of an active product.");
        }

        _variants.Remove(variant);

        UpdateTimestamp();
    }

    public bool ClearPrimaryImage()
    {
        var hadPrimary = false;

        foreach (var existingImage in _images)
        {
            if (existingImage.IsPrimary)
            {
                existingImage.SetPrimary(false);
                hadPrimary = true;
            }
        }

        if (hadPrimary)
        {
            UpdateTimestamp();
        }

        return hadPrimary;
    }

    public void UpdateImage(
        Guid imageId,
        string imageUrl,
        int sortOrder,
        bool isPrimary)
    {
        var image = _images.FirstOrDefault(existing => existing.Id == imageId);

        if (image is null)
            throw new DomainException("Product image was not found.");

        image.SetImageUrl(imageUrl);
        image.SetSortOrder(sortOrder);

        if (isPrimary)
        {
            foreach (var existingImage in _images)
            {
                if (existingImage.Id != imageId)
                {
                    existingImage.SetPrimary(false);
                }
            }

            image.SetPrimary(true);
        }
        else
        {
            image.SetPrimary(false);
        }

        UpdateTimestamp();
    }

    public void SetPrimaryImage(Guid imageId)
    {
        var image = _images.FirstOrDefault(existing => existing.Id == imageId);

        if (image is null)
            throw new DomainException("Product image was not found.");

        foreach (var existingImage in _images)
        {
            existingImage.SetPrimary(existingImage.Id == imageId);
        }

        UpdateTimestamp();
    }

    public void RemoveImage(Guid imageId)
    {
        var image = _images.FirstOrDefault(existing => existing.Id == imageId);

        if (image is null)
            throw new DomainException("Product image was not found.");

        _images.Remove(image);

        UpdateTimestamp();
    }

    private void UpdateTimestamp()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
