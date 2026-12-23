namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.SetPrimaryProductImage;

public sealed record SetPrimaryProductImageCommand(
    Guid ProductId,
    Guid ImageId
);
