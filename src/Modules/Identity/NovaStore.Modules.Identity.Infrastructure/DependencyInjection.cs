using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Infrastructure.Persistence;
using NovaStore.Modules.Identity.Infrastructure.Repositories;
using NovaStore.Modules.Identity.Infrastructure.Security;

namespace NovaStore.Modules.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("IdentityDatabase")
            ?? configuration.GetConnectionString("CatalogDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'IdentityDatabase' was not found.");
        }

        services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    IdentityDbContext.SchemaName));
        });

        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        var jwtOptions = new JwtOptions
        {
            Issuer = jwtSection[nameof(JwtOptions.Issuer)] ?? string.Empty,
            Audience = jwtSection[nameof(JwtOptions.Audience)] ?? string.Empty,
            SigningKey = jwtSection[nameof(JwtOptions.SigningKey)] ?? string.Empty,
            AccessTokenMinutes = int.TryParse(
                jwtSection[nameof(JwtOptions.AccessTokenMinutes)],
                out var accessMinutes) && accessMinutes > 0
                    ? accessMinutes
                    : 30,
            RefreshTokenDays = int.TryParse(
                jwtSection[nameof(JwtOptions.RefreshTokenDays)],
                out var refreshDays) && refreshDays > 0
                    ? refreshDays
                    : 7
        };

        if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) ||
            jwtOptions.SigningKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Configuration 'Jwt:SigningKey' must be at least 32 characters long.");
        }

        services.AddSingleton(jwtOptions);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IIdentityUnitOfWork>(
            serviceProvider =>
                serviceProvider.GetRequiredService<IdentityDbContext>());

        return services;
    }
}
