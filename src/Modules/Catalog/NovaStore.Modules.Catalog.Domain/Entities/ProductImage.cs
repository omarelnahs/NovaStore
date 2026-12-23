
namespace NovaStore.Modules.Catalog.Domain.Entities;

public class ProductImage
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public int SortOrder { get; private set; }

    public bool IsPrimary { get; private set; }

    private ProductImage()
    {
    }

    public ProductImage(string imageUrl, int sortOrder = 0)
    {
        Id = Guid.NewGuid();

        SetImageUrl(imageUrl);
        SetSortOrder(sortOrder);
    }

    public void SetProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));

        ProductId = productId;
    }

    public void SetImageUrl(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException(
                "Image URL is required.",
                nameof(imageUrl));

        var normalizedUrl = imageUrl.Trim();

        if (normalizedUrl.Length > 2048)
            throw new ArgumentException(
                "Image URL cannot exceed 2048 characters.",
                nameof(imageUrl));

        ImageUrl = normalizedUrl;
    }

    public void SetSortOrder(int sortOrder)
    {
        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(
                nameof(sortOrder),
                "Sort order cannot be negative.");

        SortOrder = sortOrder;
    }

    public void SetPrimary(bool isPrimary)
    {
        IsPrimary = isPrimary;
    }
}
