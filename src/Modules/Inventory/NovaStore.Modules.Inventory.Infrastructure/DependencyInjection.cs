using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Application.Interfaces.Repositories;
using NovaStore.Modules.Inventory.Infrastructure.Persistence;
using NovaStore.Modules.Inventory.Infrastructure.Repositories;

namespace NovaStore.Modules.Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("InventoryDatabase")
            ?? configuration.GetConnectionString("CatalogDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'InventoryDatabase' was not found.");
        }

        services.AddDbContext<InventoryDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    InventoryDbContext.SchemaName));
        });

        services.AddScoped<IStockItemRepository, StockItemRepository>();

        services.AddScoped<IInventoryUnitOfWork>(
            serviceProvider =>
                serviceProvider.GetRequiredService<InventoryDbContext>());

        return services;
    }
}
