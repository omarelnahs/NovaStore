using NovaStore.Modules.Catalog.Domain.Enums;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductDetailsDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Slug,
    string? Description,
    ProductStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyList<ProductVariantDto> Variants,
    IReadOnlyList<ProductImageDto> Images
);
