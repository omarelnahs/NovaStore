namespace NovaStore.Modules.Inventory.Application.Interfaces;

public interface IVariantExistenceChecker
{
    Task<bool> VariantExistsAsync(
        Guid productVariantId,
        CancellationToken cancellationToken = default);
}
