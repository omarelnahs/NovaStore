namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductImage;

public sealed record DeleteProductImageCommand(
    Guid ProductId,
    Guid ImageId
);
