using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.Domain.Entities;

public class ProductVariant
{
    private readonly List<ProductVariantOption> _options = new();

    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public string SKU { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public decimal? CompareAtPrice { get; private set; }

    public bool IsActive { get; private set; } = true;

    public IReadOnlyCollection<ProductVariantOption> Options => _options;

    private ProductVariant()
    {
    }

    public ProductVariant(string sku, decimal price, decimal? compareAtPrice = null)
    {
        Id = Guid.NewGuid();

        SetSKU(sku);
        SetPricing(price, compareAtPrice);
    }

    public void SetProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));

        ProductId = productId;
    }

    public void SetSKU(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException(
                "SKU is required.",
                nameof(sku));

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (normalizedSku.Length > 80)
            throw new ArgumentException(
                "SKU cannot exceed 80 characters.",
                nameof(sku));

        SKU = normalizedSku;
    }

    public void SetPricing(decimal price, decimal? compareAtPrice)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Price cannot be negative.");

        if (compareAtPrice.HasValue)
        {
            if (compareAtPrice.Value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(compareAtPrice),
                    "Compare-at price cannot be negative.");

            if (compareAtPrice.Value <= price)
                throw new DomainException(
                    "Compare-at price must be greater than price.");
        }

        Price = price;
        CompareAtPrice = compareAtPrice;
    }

    public void SetPrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Price cannot be negative.");

        if (CompareAtPrice.HasValue && CompareAtPrice.Value <= price)
            throw new DomainException(
                "Price must be less than compare-at price.");

        Price = price;
    }

    public void SetCompareAtPrice(decimal? compareAtPrice)
    {
        if (compareAtPrice.HasValue)
        {
            if (compareAtPrice.Value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(compareAtPrice),
                    "Compare-at price cannot be negative.");

            if (compareAtPrice.Value <= Price)
                throw new DomainException(
                    "Compare-at price must be greater than price.");
        }

        CompareAtPrice = compareAtPrice;
    }

    public void AddOption(string name, string value)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Option name is required.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Option value is required.",
                nameof(value));

        var normalizedName = name.Trim();

        if (_options.Any(option =>
            option.Name.Equals(
                normalizedName,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException(
                $"Option '{normalizedName}' already exists.");
        }

        var option = new ProductVariantOption(
            normalizedName,
            value.Trim());

        option.SetProductVariantId(Id);

        _options.Add(option);
    }

    public void ReplaceOptions(IEnumerable<(string Name, string Value)> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var normalizedOptions = new List<(string Name, string Value)>();
        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, value) in options)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Option name is required.",
                    nameof(options));

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Option value is required.",
                    nameof(options));

            var normalizedName = name.Trim();
            var normalizedValue = value.Trim();

            if (!seenNames.Add(normalizedName))
                throw new DomainException(
                    $"Duplicate option '{normalizedName}'.");

            normalizedOptions.Add((normalizedName, normalizedValue));
        }

        _options.RemoveAll(existing => !seenNames.Contains(existing.Name));

        foreach (var (normalizedName, normalizedValue) in normalizedOptions)
        {
            var existing = _options.FirstOrDefault(option =>
                option.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase));

            if (existing is not null)
            {
                existing.SetName(normalizedName);
                existing.SetValue(normalizedValue);
            }
            else
            {
                AddOption(normalizedName, normalizedValue);
            }
        }
    }

    internal void Deactivate()
    {
        IsActive = false;
    }

    internal void Activate()
    {
        IsActive = true;
    }
}
