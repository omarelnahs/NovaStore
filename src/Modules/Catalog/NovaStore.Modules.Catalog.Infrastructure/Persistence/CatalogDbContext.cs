using Microsoft.EntityFrameworkCore;
using NovaStore.Modules.Catalog.Application.Interfaces;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Infrastructure.Persistence;

public sealed class CatalogDbContext : DbContext, ICatalogUnitOfWork
{
    public CatalogDbContext(
        DbContextOptions<CatalogDbContext> options)
        : base(options)
    {
    }

    // Categories
    public DbSet<Category> Categories => Set<Category>();

    // Products
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductVariant> ProductVariants =>
        Set<ProductVariant>();

    public DbSet<ProductVariantOption> ProductVariantOptions =>
        Set<ProductVariantOption>();

    public DbSet<ProductImage> ProductImages =>
        Set<ProductImage>();

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        var strategy = Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await Database.BeginTransactionAsync(
                cancellationToken);

            try
            {
                await action(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CatalogDbContext).Assembly);
    }
}
