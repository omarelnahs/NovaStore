namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductImageDto(
    Guid Id,
    Guid ProductId,
    string ImageUrl,
    int SortOrder,
    bool IsPrimary
);
