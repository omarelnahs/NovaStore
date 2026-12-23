using Microsoft.AspNetCore.Authentication;
using NovaStore.Api.Authentication;
using NovaStore.Api.Integration;
using NovaStore.Api.Middleware;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.Modules.Catalog.Application;
using NovaStore.Modules.Catalog.Infrastructure;
using NovaStore.Modules.Identity.Application;
using NovaStore.Modules.Identity.Infrastructure;
using NovaStore.Modules.Identity.Infrastructure.Persistence;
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

// Identity Module
builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure(builder.Configuration);

// Auth & Current User
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

builder.Services
    .AddAuthentication(JwtAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, JwtAuthenticationHandler>(
        JwtAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization();

// API Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    await IdentityDataSeeder.SeedDevelopmentAdminAsync(
        app.Services,
        app.Configuration,
        app.Logger);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
