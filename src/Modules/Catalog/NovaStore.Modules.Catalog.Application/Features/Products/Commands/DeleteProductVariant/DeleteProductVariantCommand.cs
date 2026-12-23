namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductVariant;

public sealed record DeleteProductVariantCommand(
    Guid ProductId,
    Guid VariantId
);
