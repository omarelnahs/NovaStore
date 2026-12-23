namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductVariantDto(
    Guid Id,
    Guid ProductId,
    string SKU,
    decimal Price,
    decimal? CompareAtPrice,
    bool IsActive,
    IReadOnlyList<ProductVariantOptionDto> Options
);
