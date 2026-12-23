using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record ProductVariantOptionRequest(
    [Required]
    [StringLength(80, MinimumLength = 1)]
    string Name,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Value
);
