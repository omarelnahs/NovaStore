
using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Catalog.Application.DTOs.Products;

public sealed record CreateProductRequest(
    Guid CategoryId,

    [Required]
    [StringLength(200, MinimumLength = 1)]
    string Name,

    [Required]
    [StringLength(220, MinimumLength = 1)]
    string Slug,

    [StringLength(4000)]
    string? Description
);
