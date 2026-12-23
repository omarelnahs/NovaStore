using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Domain.Enums;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ActivateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ArchiveProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.MoveProductToDraft;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetAllProducts;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetProductById;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetProductBySlug;

namespace NovaStore.Api.Controllers.Catalog;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly GetAllProductsHandler _getAllProductsHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;
    private readonly GetProductBySlugHandler _getProductBySlugHandler;
    private readonly UpdateProductHandler _updateProductHandler;
    private readonly ActivateProductHandler _activateProductHandler;
    private readonly MoveProductToDraftHandler _moveProductToDraftHandler;
    private readonly ArchiveProductHandler _archiveProductHandler;

    public ProductsController(
        CreateProductHandler createProductHandler,
        GetAllProductsHandler getAllProductsHandler,
        GetProductByIdHandler getProductByIdHandler,
        GetProductBySlugHandler getProductBySlugHandler,
        UpdateProductHandler updateProductHandler,
        ActivateProductHandler activateProductHandler,
        MoveProductToDraftHandler moveProductToDraftHandler,
        ArchiveProductHandler archiveProductHandler)
    {
        _createProductHandler = createProductHandler;
        _getAllProductsHandler = getAllProductsHandler;
        _getProductByIdHandler = getProductByIdHandler;
        _getProductBySlugHandler = getProductBySlugHandler;
        _updateProductHandler = updateProductHandler;
        _activateProductHandler = activateProductHandler;
        _moveProductToDraftHandler = moveProductToDraftHandler;
        _archiveProductHandler = archiveProductHandler;
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(request);

        var product = await _createProductHandler.HandleAsync(
            command,
            cancellationToken);

        return Created(
            $"/api/products/{product.Id}",
            product);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] ProductStatus? status = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDirection = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllProductsQuery(
            page,
            pageSize,
            categoryId,
            status,
            search,
            sortBy,
            sortDirection);

        var products = await _getAllProductsHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDetailsDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);

        var product = await _getProductByIdHandler.HandleAsync(
            query,
            cancellationToken);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<ProductDetailsDto>> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var product = await _getProductBySlugHandler.HandleAsync(
            new GetProductBySlugQuery(slug),
            cancellationToken);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _updateProductHandler.HandleAsync(
            new UpdateProductCommand(id, request),
            cancellationToken);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _activateProductHandler.HandleAsync(
            new ActivateProductCommand(id),
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/draft")]
    public async Task<IActionResult> MoveToDraft(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _moveProductToDraftHandler.HandleAsync(
            new MoveProductToDraftCommand(id),
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/archive")]
    public async Task<IActionResult> Archive(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _archiveProductHandler.HandleAsync(
            new ArchiveProductCommand(id),
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }
}
