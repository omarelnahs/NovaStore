using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;

public sealed class DeleteCategoryHandler
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public DeleteCategoryHandler(
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        DeleteCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (category is null)
            return false;

        var hasProducts = await _categoryRepository.HasProductsAsync(
            command.Id,
            cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "Cannot delete category because it contains products.");
        }

        var hasChildCategories =
            await _categoryRepository.HasChildCategoriesAsync(
                command.Id,
                cancellationToken);

        if (hasChildCategories)
        {
            throw new ConflictException(
                "Cannot delete category because it has child categories.");
        }

        _categoryRepository.Remove(category);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
