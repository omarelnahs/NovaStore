using NovaStore.Modules.Catalog.Application.DTOs.Categories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Guid Id,
    UpdateCategoryRequest Request
);
