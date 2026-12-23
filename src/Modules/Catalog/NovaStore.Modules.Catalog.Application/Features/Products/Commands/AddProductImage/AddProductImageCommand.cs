using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;

public sealed record AddProductImageCommand(
    Guid ProductId,
    AddProductImageRequest Request
);
