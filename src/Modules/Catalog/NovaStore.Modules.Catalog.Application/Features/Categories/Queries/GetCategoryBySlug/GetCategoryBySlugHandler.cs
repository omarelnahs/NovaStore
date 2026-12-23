using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetCategoryBySlug;

public sealed class GetCategoryBySlugHandler
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoryBySlugHandler(
        ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDto?> HandleAsync(
        GetCategoryBySlugQuery query,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetBySlugAsync(
            query.Slug,
            cancellationToken);

        if (category is null)
            return null;

        return new CategoryDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.ParentCategoryId,
            category.IsActive);
    }
}
