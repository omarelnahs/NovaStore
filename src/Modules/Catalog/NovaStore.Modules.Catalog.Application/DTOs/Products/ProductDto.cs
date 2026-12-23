
using NovaStore.Modules.Catalog.Domain.Enums;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Slug,
    string? Description,
    ProductStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);
