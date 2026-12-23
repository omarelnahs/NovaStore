using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.SetPrimaryProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductImage;

namespace NovaStore.Api.Controllers.Catalog;

[ApiController]
[Route("api/products/{productId:guid}/images")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class ProductImagesController : ControllerBase
{
    private readonly AddProductImageHandler _addProductImageHandler;
    private readonly UpdateProductImageHandler _updateProductImageHandler;
    private readonly SetPrimaryProductImageHandler _setPrimaryProductImageHandler;
    private readonly DeleteProductImageHandler _deleteProductImageHandler;

    public ProductImagesController(
        AddProductImageHandler addProductImageHandler,
        UpdateProductImageHandler updateProductImageHandler,
        SetPrimaryProductImageHandler setPrimaryProductImageHandler,
        DeleteProductImageHandler deleteProductImageHandler)
    {
        _addProductImageHandler = addProductImageHandler;
        _updateProductImageHandler = updateProductImageHandler;
        _setPrimaryProductImageHandler = setPrimaryProductImageHandler;
        _deleteProductImageHandler = deleteProductImageHandler;
    }

    [HttpPost]
    public async Task<ActionResult<ProductImageDto>> Add(
        Guid productId,
        [FromBody] AddProductImageRequest request,
        CancellationToken cancellationToken)
    {
        var image = await _addProductImageHandler.HandleAsync(
            new AddProductImageCommand(productId, request),
            cancellationToken);

        return Created(
            $"/api/products/{productId}/images/{image.Id}",
            image);
    }

    [HttpPut("{imageId:guid}")]
    public async Task<ActionResult<ProductImageDto>> Update(
        Guid productId,
        Guid imageId,
        [FromBody] UpdateProductImageRequest request,
        CancellationToken cancellationToken)
    {
        var image = await _updateProductImageHandler.HandleAsync(
            new UpdateProductImageCommand(productId, imageId, request),
            cancellationToken);

        return Ok(image);
    }

    [HttpPatch("{imageId:guid}/primary")]
    public async Task<IActionResult> SetPrimary(
        Guid productId,
        Guid imageId,
        CancellationToken cancellationToken)
    {
        await _setPrimaryProductImageHandler.HandleAsync(
            new SetPrimaryProductImageCommand(productId, imageId),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{imageId:guid}")]
    public async Task<IActionResult> Delete(
        Guid productId,
        Guid imageId,
        CancellationToken cancellationToken)
    {
        await _deleteProductImageHandler.HandleAsync(
            new DeleteProductImageCommand(productId, imageId),
            cancellationToken);

        return NoContent();
    }
}
