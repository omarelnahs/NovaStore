using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ChangeProductVariantStatus;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductVariant;

namespace NovaStore.Api.Controllers.Catalog;

[ApiController]
[Route("api/products/{productId:guid}/variants")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class ProductVariantsController : ControllerBase
{
    private readonly AddProductVariantHandler _addProductVariantHandler;
    private readonly UpdateProductVariantHandler _updateProductVariantHandler;
    private readonly ChangeProductVariantStatusHandler _changeProductVariantStatusHandler;
    private readonly DeleteProductVariantHandler _deleteProductVariantHandler;

    public ProductVariantsController(
        AddProductVariantHandler addProductVariantHandler,
        UpdateProductVariantHandler updateProductVariantHandler,
        ChangeProductVariantStatusHandler changeProductVariantStatusHandler,
        DeleteProductVariantHandler deleteProductVariantHandler)
    {
        _addProductVariantHandler = addProductVariantHandler;
        _updateProductVariantHandler = updateProductVariantHandler;
        _changeProductVariantStatusHandler = changeProductVariantStatusHandler;
        _deleteProductVariantHandler = deleteProductVariantHandler;
    }

    [HttpPost]
    public async Task<ActionResult<ProductVariantDto>> Add(
        Guid productId,
        [FromBody] CreateProductVariantRequest request,
        CancellationToken cancellationToken)
    {
        var variant = await _addProductVariantHandler.HandleAsync(
            new AddProductVariantCommand(productId, request),
            cancellationToken);

        return Created(
            $"/api/products/{productId}/variants/{variant.Id}",
            variant);
    }

    [HttpPut("{variantId:guid}")]
    public async Task<ActionResult<ProductVariantDto>> Update(
        Guid productId,
        Guid variantId,
        [FromBody] UpdateProductVariantRequest request,
        CancellationToken cancellationToken)
    {
        var variant = await _updateProductVariantHandler.HandleAsync(
            new UpdateProductVariantCommand(productId, variantId, request),
            cancellationToken);

        return Ok(variant);
    }

    [HttpPatch("{variantId:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid productId,
        Guid variantId,
        [FromBody] ChangeProductVariantStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _changeProductVariantStatusHandler.HandleAsync(
            new ChangeProductVariantStatusCommand(
                productId,
                variantId,
                request.IsActive),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{variantId:guid}")]
    public async Task<IActionResult> Delete(
        Guid productId,
        Guid variantId,
        CancellationToken cancellationToken)
    {
        await _deleteProductVariantHandler.HandleAsync(
            new DeleteProductVariantCommand(productId, variantId),
            cancellationToken);

        return NoContent();
    }
}
