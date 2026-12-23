using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Catalog.Application.DTOs.Categories;

public sealed record CreateCategoryRequest(
    [Required]
    [StringLength(150, MinimumLength = 1)]
    string Name,

    [Required]
    [StringLength(180, MinimumLength = 1)]
    string Slug,

    [StringLength(1000)]
    string? Description,

    Guid? ParentCategoryId
);