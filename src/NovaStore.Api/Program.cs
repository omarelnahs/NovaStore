using NovaStore.Api.Integration;
using NovaStore.Api.Middleware;
using NovaStore.Modules.Catalog.Application;
using NovaStore.Modules.Catalog.Infrastructure;
using NovaStore.Modules.Inventory.Application;
using NovaStore.Modules.Inventory.Application.Interfaces;
using NovaStore.Modules.Inventory.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Catalog Module
builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure(builder.Configuration);

// Inventory Module
builder.Services.AddInventoryApplication();
builder.Services.AddInventoryInfrastructure(builder.Configuration);
builder.Services.AddScoped<IVariantExistenceChecker, CatalogVariantExistenceChecker>();

// API Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
