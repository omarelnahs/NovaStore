using NovaStore.Modules.Catalog.Application.Interfaces;

namespace NovaStore.Modules.Catalog.UnitTests.Fakes;

internal sealed class FakeUnitOfWork : ICatalogUnitOfWork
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
