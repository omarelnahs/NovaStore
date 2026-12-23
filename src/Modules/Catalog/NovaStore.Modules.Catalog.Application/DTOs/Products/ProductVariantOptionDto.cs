namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductVariantOptionDto(
    Guid Id,
    string Name,
    string Value
);
