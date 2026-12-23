
using NovaStore.Modules.Catalog.Application.DTOs.Products;

namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    CreateProductRequest Request
);
