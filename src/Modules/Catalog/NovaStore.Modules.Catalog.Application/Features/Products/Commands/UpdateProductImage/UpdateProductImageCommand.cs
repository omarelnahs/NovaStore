using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductImage;

public sealed record UpdateProductImageCommand(
    Guid ProductId,
    Guid ImageId,
    UpdateProductImageRequest Request
);
