using Microsoft.Extensions.DependencyInjection;
using NovaStore.Modules.Identity.Application.Features.Auth;
using NovaStore.Modules.Identity.Application.Features.Users;

namespace NovaStore.Modules.Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(
        this IServiceCollection services)
    {
        // Auth Handlers
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginHandler>();
        services.AddScoped<RefreshTokenHandler>();
        services.AddScoped<LogoutHandler>();

        // User Handlers
        services.AddScoped<GetCurrentUserHandler>();
        services.AddScoped<GetUsersHandler>();
        services.AddScoped<GetUserByIdHandler>();
        services.AddScoped<ChangeUserRoleHandler>();
        services.AddScoped<ChangeUserStatusHandler>();

        return services;
    }
}
