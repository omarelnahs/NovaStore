using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Domain.Entities;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Infrastructure.Persistence;

public static class IdentityDataSeeder
{
    public static async Task SeedDevelopmentAdminAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var section = configuration.GetSection("AdminSeed");
        var enabled = bool.TryParse(section["Enabled"], out var parsed) && parsed;

        if (!enabled)
            return;

        var email = section["Email"];
        var password = section["Password"];
        var firstName = section["FirstName"] ?? "System";
        var lastName = section["LastName"] ?? "Admin";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        try
        {
            using var scope = serviceProvider.CreateScope();
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IIdentityUnitOfWork>();

            if (await userRepository.AnyAdminExistsAsync(cancellationToken))
                return;

            var admin = new User(
                email,
                passwordHasher.HashPassword(password),
                firstName,
                lastName,
                UserRole.Admin);

            await userRepository.AddAsync(admin, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Seeded initial development Admin account: {Email}", admin.Email);
        }
        catch (SqlException ex)
        {
            logger.LogWarning(
                ex,
                "Skipping development Admin seed (apply Identity migrations first).");
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Skipping development Admin seed due to an unexpected startup error.");
        }
    }
}
