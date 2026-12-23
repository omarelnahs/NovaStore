namespace NovaStore.Modules.Catalog.Application.Features.Products.Commands.ChangeProductVariantStatus;

public sealed record ChangeProductVariantStatusCommand(
    Guid ProductId,
    Guid VariantId,
    bool IsActive
);
