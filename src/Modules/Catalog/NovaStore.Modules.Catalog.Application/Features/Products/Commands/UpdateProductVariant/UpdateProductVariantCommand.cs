using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductVariant;

public sealed record UpdateProductVariantCommand(
    Guid ProductId,
    Guid VariantId,
    UpdateProductVariantRequest Request
);
