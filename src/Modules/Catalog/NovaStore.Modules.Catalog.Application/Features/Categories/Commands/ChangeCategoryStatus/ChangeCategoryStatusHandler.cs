using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.ChangeCategoryStatus;

public sealed class ChangeCategoryStatusHandler
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public ChangeCategoryStatusHandler(
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        ChangeCategoryStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (category is null)
            return false;

        if (command.IsActive)
            category.Activate();
        else
            category.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
