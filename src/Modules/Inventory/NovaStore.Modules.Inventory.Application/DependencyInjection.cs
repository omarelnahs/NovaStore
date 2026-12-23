using Microsoft.Extensions.DependencyInjection;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.AdjustStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.CommitReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ExpireStaleReservations;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.InitializeStockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReleaseReservation;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.ReserveStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestockItem;
using NovaStore.Modules.Inventory.Application.Features.Stock.Commands.RestoreStock;
using NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockByVariantId;
using NovaStore.Modules.Inventory.Application.Features.Stock.Queries.GetStockItems;

namespace NovaStore.Modules.Inventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryApplication(
        this IServiceCollection services)
    {
        // Stock Queries
        services.AddScoped<GetStockItemsHandler>();
        services.AddScoped<GetStockByVariantIdHandler>();

        // Stock Commands
        services.AddScoped<InitializeStockItemHandler>();
        services.AddScoped<RestockItemHandler>();
        services.AddScoped<AdjustStockHandler>();
        services.AddScoped<RestoreStockHandler>();

        // Reservation Commands
        services.AddScoped<ReserveStockHandler>();
        services.AddScoped<CommitReservationHandler>();
        services.AddScoped<ReleaseReservationHandler>();
        services.AddScoped<ExpireStaleReservationsHandler>();

        return services;
    }
}
