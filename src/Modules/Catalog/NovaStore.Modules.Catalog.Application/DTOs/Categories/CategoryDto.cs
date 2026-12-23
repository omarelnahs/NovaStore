
namespace NovaStore.Modules.Catalog.Application.DTOs.Categories;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ParentCategoryId,
    bool IsActive
);
