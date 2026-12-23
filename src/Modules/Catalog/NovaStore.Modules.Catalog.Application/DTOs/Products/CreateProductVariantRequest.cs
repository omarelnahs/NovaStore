using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record CreateProductVariantRequest(
    [Required]
    [StringLength(80, MinimumLength = 1)]
    string SKU,

    [Range(0, double.MaxValue)]
    decimal Price,

    [Range(0, double.MaxValue)]
    decimal? CompareAtPrice,

    IReadOnlyList<ProductVariantOptionRequest>? Options
);
