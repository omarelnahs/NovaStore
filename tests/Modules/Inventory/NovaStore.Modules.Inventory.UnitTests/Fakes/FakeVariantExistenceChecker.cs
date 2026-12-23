using NovaStore.Modules.Inventory.Application.Interfaces;

namespace NovaStore.Modules.Inventory.UnitTests.Fakes;

internal sealed class FakeVariantExistenceChecker : IVariantExistenceChecker
{
    public HashSet<Guid> ExistingVariantIds { get; } = new();

    public Task<bool> VariantExistsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ExistingVariantIds.Contains(productVariantId));
    }
}
