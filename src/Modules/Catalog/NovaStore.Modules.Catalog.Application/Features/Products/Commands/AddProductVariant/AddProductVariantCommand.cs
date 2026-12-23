using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductVariant;

public sealed record AddProductVariantCommand(
    Guid ProductId,
    CreateProductVariantRequest Request
);
