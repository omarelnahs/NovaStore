using NovaStore.Modules.Catalog.Application.DTOs.Categories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    CreateCategoryRequest Request
);
