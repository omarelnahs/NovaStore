
using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    UpdateProductRequest Request
);
