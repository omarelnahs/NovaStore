namespace NovaStore.Modules.Catalog.Application.Features.Categories.Commands.ChangeCategoryStatus;

public sealed record ChangeCategoryStatusCommand(
    Guid Id,
    bool IsActive
);
