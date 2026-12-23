using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;

public sealed class CreateCategoryHandler
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public CreateCategoryHandler(
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoryDto> HandleAsync(
        CreateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        if (request.ParentCategoryId.HasValue)
        {
            if (request.ParentCategoryId.Value == Guid.Empty)
            {
                throw new ValidationException(
                    "Parent category ID cannot be empty.");
            }

            var parentCategory = await _categoryRepository.GetByIdAsync(
                request.ParentCategoryId.Value,
                cancellationToken);

            if (parentCategory is null)
            {
                throw new NotFoundException(
                    "The specified parent category does not exist.");
            }
        }

        var slugExists = await _categoryRepository.ExistsBySlugAsync(
            request.Slug,
            cancellationToken: cancellationToken);

        if (slugExists)
        {
            throw new ConflictException(
                "A category with this slug already exists.");
        }

        var category = new Category(
            request.Name,
            request.Slug,
            request.Description);

        category.SetParentCategoryId(request.ParentCategoryId);

        await _categoryRepository.AddAsync(
            category,
            cancellationToken);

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
