
namespace NovaStore.Modules.Catalog.Domain.Entities;

public class ProductVariantOption
{
    public Guid Id { get; private set; }

    public Guid ProductVariantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Value { get; private set; } = string.Empty;

    private ProductVariantOption()
    {
    }

    public ProductVariantOption(string name, string value)
    {
        Id = Guid.NewGuid();

        SetName(name);
        SetValue(value);
    }

    public void SetProductVariantId(Guid productVariantId)
    {
        if (productVariantId == Guid.Empty)
            throw new ArgumentException(
                "Product variant ID cannot be empty.",
                nameof(productVariantId));

        ProductVariantId = productVariantId;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Option name is required.",
                nameof(name));

        var normalizedName = name.Trim();

        if (normalizedName.Length > 80)
            throw new ArgumentException(
                "Option name cannot exceed 80 characters.",
                nameof(name));

        Name = normalizedName;
    }

    public void SetValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Option value is required.",
                nameof(value));

        var normalizedValue = value.Trim();

        if (normalizedValue.Length > 100)
            throw new ArgumentException(
                "Option value cannot exceed 100 characters.",
                nameof(value));

        Value = normalizedValue;
    }
}
