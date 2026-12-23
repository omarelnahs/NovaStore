
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Application.Interfaces.Repositories;
using NovaStore.Modules.Catalog.Domain.Entities;

using NovaStore.BuildingBlocks.Exceptions;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICatalogUnitOfWork _unitOfWork;

    public CreateProductHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ICatalogUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductDto> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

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
            cancellationToken: cancellationToken);

        if (slugExists)
        {
            throw new ConflictException(
                "A product with this slug already exists.");
        }

        var product = new Product(
            request.CategoryId,
            request.Name,
            request.Slug,
            request.Description);

        await _productRepository.AddAsync(
            product,
            cancellationToken);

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
