using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record UpdateProductImageRequest(
    [Required]
    [StringLength(2048, MinimumLength = 1)]
    string ImageUrl,

    [Range(0, int.MaxValue)]
    int SortOrder,

    bool IsPrimary
);
