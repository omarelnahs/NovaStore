
using NovaStore.Modules.Catalog.Application;
using NovaStore.Modules.Catalog.Infrastructure;
using NovaStore.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Application Layer
builder.Services.AddCatalogApplication();

// Infrastructure Layer
builder.Services.AddCatalogInfrastructure(builder.Configuration);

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
