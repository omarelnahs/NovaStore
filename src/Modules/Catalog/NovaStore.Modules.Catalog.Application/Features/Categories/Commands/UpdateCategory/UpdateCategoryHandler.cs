using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;

public sealed class UpdateCategoryHandler
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public UpdateCategoryHandler(
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoryDto?> HandleAsync(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (category is null)
            return null;

        var request = command.Request;

        // Normalize slug before checking uniqueness.
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();

        var slugExists = await _categoryRepository.ExistsBySlugAsync(
            normalizedSlug,
            command.Id,
            cancellationToken);

        if (slugExists)
        {
            throw new ConflictException(
                "A category with this slug already exists.");
        }

        // Validate parent category existence and prevent circular hierarchy.
        if (request.ParentCategoryId.HasValue)
        {
            if (request.ParentCategoryId.Value == Guid.Empty)
            {
                throw new ValidationException(
                    "Parent category ID cannot be empty.");
            }

            if (request.ParentCategoryId.Value == command.Id)
            {
                throw new ValidationException(
                    "A category cannot be its own parent.");
            }

            var parentCategory = await _categoryRepository.GetByIdAsync(
                request.ParentCategoryId.Value,
                cancellationToken);

            if (parentCategory is null)
            {
                throw new NotFoundException(
                    "The specified parent category does not exist.");
            }

            var currentParentId = parentCategory.ParentCategoryId;
            var visited = new HashSet<Guid> { parentCategory.Id };

            while (currentParentId.HasValue)
            {
                if (currentParentId.Value == command.Id)
                {
                    throw new ConflictException(
                        "Cannot assign a descendant category as the parent category.");
                }

                if (!visited.Add(currentParentId.Value))
                {
                    break;
                }

                currentParentId = await _categoryRepository.GetParentCategoryIdAsync(
                    currentParentId.Value,
                    cancellationToken);
            }
        }

        category.SetName(request.Name);
        category.SetSlug(normalizedSlug);
        category.SetDescription(request.Description);
        category.SetParentCategoryId(request.ParentCategoryId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.ParentCategoryId,
            category.IsActive);
    }
}
