using NovaStore.Modules.Inventory.Application.Interfaces;

namespace NovaStore.Modules.Inventory.UnitTests.Fakes;

internal sealed class FakeInventoryUnitOfWork : IInventoryUnitOfWork
{
    public int SaveChangesCalls { get; private set; }

    public int TransactionCalls { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCalls++;
        return Task.FromResult(1);
    }

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        TransactionCalls++;
        await action(cancellationToken);
    }
}
