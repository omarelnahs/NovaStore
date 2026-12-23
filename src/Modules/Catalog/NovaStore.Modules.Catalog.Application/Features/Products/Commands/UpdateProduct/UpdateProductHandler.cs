
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;

using NovaStore.BuildingBlocks.Exceptions;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public UpdateProductHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductDto?> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        var product = await _productRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (product is null)
            return null;

        if (request.CategoryId == Guid.Empty)
        {
            throw new ValidationException(
                "Category ID cannot be empty.");
        }

        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId,
            cancellationToken);

        if (category is null)
        {
            throw new NotFoundException(
                "The specified category does not exist.");
        }

        var slugExists = await _productRepository.ExistsBySlugAsync(
            request.Slug,
            command.Id,
            cancellationToken);

        if (slugExists)
        {
            throw new ConflictException(
                "A product with this slug already exists.");
        }

        product.SetCategoryId(request.CategoryId);
        product.SetName(request.Name);
        product.SetSlug(request.Slug);
        product.SetDescription(request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Slug,
            product.Description,
            product.Status,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}
