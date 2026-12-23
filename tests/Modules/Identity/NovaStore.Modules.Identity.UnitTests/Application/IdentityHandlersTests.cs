using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Features.Auth;
using NovaStore.Modules.Identity.Application.Features.Users;
using NovaStore.Modules.Identity.Domain.Enums;
using NovaStore.Modules.Identity.Infrastructure.Security;
using NovaStore.Modules.Identity.UnitTests.Fakes;

namespace NovaStore.Modules.Identity.UnitTests.Application;

public sealed class IdentityHandlersTests
{
    private static (FakeUserRepository Repo, FakeIdentityUnitOfWork Uow, Pbkdf2PasswordHasher Hasher, JwtTokenService Tokens)
        CreateDependencies()
    {
        var repo = new FakeUserRepository();
        var uow = new FakeIdentityUnitOfWork();
        var hasher = new Pbkdf2PasswordHasher();
        var tokens = new JwtTokenService(new JwtOptions
        {
            Issuer = "NovaStore.Tests",
            Audience = "NovaStore.Tests.Client",
            SigningKey = "super-secret-unit-test-signing-key-with-plenty-of-length-123456!",
            AccessTokenMinutes = 30,
            RefreshTokenDays = 7
        });

        return (repo, uow, hasher, tokens);
    }

    [Fact]
    public async Task Register_HappyPath_DuplicateEmail_AndWeakPassword()
    {
        var (repo, uow, hasher, tokens) = CreateDependencies();
        var handler = new RegisterUserHandler(repo, hasher, tokens, uow);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new RegisterUserCommand(
                new RegisterRequest("a@example.com", "onlyletters", "A", "B"))));

        var response = await handler.HandleAsync(new RegisterUserCommand(
            new RegisterRequest("USER@Example.com", "Pass1234", "Omar", "Ali")));

        Assert.Equal("user@example.com", response.User.Email);
        Assert.Equal(UserRole.Customer, response.User.Role);
        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(response.RefreshToken));
        Assert.Equal(1, uow.SaveChangesCalls);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new RegisterUserCommand(
                new RegisterRequest("user@example.com", "Pass1234", "Omar", "Ali"))));
    }

    [Fact]
    public async Task Login_Valid_InvalidCredentials_AndDeactivatedUser()
    {
        var (repo, uow, hasher, tokens) = CreateDependencies();
        var register = new RegisterUserHandler(repo, hasher, tokens, uow);
        var login = new LoginHandler(repo, hasher, tokens, uow);

        var registered = await register.HandleAsync(new RegisterUserCommand(
            new RegisterRequest("user@example.com", "Pass1234", "Omar", "Ali")));

        var loggedIn = await login.HandleAsync(new LoginCommand(
            new LoginRequest("user@example.com", "Pass1234")));

        Assert.Equal(registered.User.Id, loggedIn.User.Id);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            login.HandleAsync(new LoginCommand(new LoginRequest("user@example.com", "WrongPass1"))));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            login.HandleAsync(new LoginCommand(new LoginRequest("missing@example.com", "Pass1234"))));

        repo.Users[0].Deactivate(DateTime.UtcNow);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            login.HandleAsync(new LoginCommand(new LoginRequest("user@example.com", "Pass1234"))));
    }

    [Fact]
    public async Task RefreshAndLogout_RotateRevokeAndRejectReplay()
    {
        var (repo, uow, hasher, tokens) = CreateDependencies();
        var register = new RegisterUserHandler(repo, hasher, tokens, uow);
        var refresh = new RefreshTokenHandler(repo, tokens, uow);
        var logout = new LogoutHandler(repo, tokens, uow);

        var initial = await register.HandleAsync(new RegisterUserCommand(
            new RegisterRequest("user@example.com", "Pass1234", "Omar", "Ali")));

        var rotated = await refresh.HandleAsync(new RefreshTokenCommand(
            new RefreshTokenRequest(initial.RefreshToken)));

        Assert.NotEqual(initial.RefreshToken, rotated.RefreshToken);

        // Replaying the old rotated refresh token must fail
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            refresh.HandleAsync(new RefreshTokenCommand(
                new RefreshTokenRequest(initial.RefreshToken))));

        // Logout revokes current token and is idempotent
        await logout.HandleAsync(new LogoutCommand(new LogoutRequest(rotated.RefreshToken)));
        await logout.HandleAsync(new LogoutCommand(new LogoutRequest(rotated.RefreshToken)));
        await logout.HandleAsync(new LogoutCommand(new LogoutRequest("non-existent-token")));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            refresh.HandleAsync(new RefreshTokenCommand(
                new RefreshTokenRequest(rotated.RefreshToken))));
    }

    [Fact]
    public async Task AdminHandlers_GuardSelfChangesAndManageRoleAndStatus()
    {
        var (repo, uow, hasher, tokens) = CreateDependencies();
        var register = new RegisterUserHandler(repo, hasher, tokens, uow);
        var changeRole = new ChangeUserRoleHandler(repo, uow);
        var changeStatus = new ChangeUserStatusHandler(repo, uow);
        var getUsers = new GetUsersHandler(repo);

        var admin = await register.HandleAsync(new RegisterUserCommand(
            new RegisterRequest("admin@example.com", "Pass1234", "Admin", "One")));
        var customer = await register.HandleAsync(new RegisterUserCommand(
            new RegisterRequest("cust@example.com", "Pass1234", "Cust", "Two")));

        await Assert.ThrowsAsync<ConflictException>(() =>
            changeRole.HandleAsync(new ChangeUserRoleCommand(admin.User.Id, UserRole.Customer, admin.User.Id)));

        await Assert.ThrowsAsync<ConflictException>(() =>
            changeStatus.HandleAsync(new ChangeUserStatusCommand(admin.User.Id, false, admin.User.Id)));

        var promoted = await changeRole.HandleAsync(
            new ChangeUserRoleCommand(customer.User.Id, UserRole.Admin, admin.User.Id));
        Assert.Equal(UserRole.Admin, promoted.Role);

        var deactivated = await changeStatus.HandleAsync(
            new ChangeUserStatusCommand(customer.User.Id, false, admin.User.Id));
        Assert.False(deactivated.IsActive);
        Assert.All(repo.Users.Single(u => u.Id == customer.User.Id).RefreshTokens, t => Assert.True(t.IsRevoked));

        var admins = await getUsers.HandleAsync(new GetUsersQuery(Role: UserRole.Admin));
        Assert.Single(admins.Items);

        var activeOnly = await getUsers.HandleAsync(new GetUsersQuery(IsActive: true));
        Assert.Single(activeOnly.Items);
        Assert.Equal(admin.User.Id, activeOnly.Items[0].Id);
    }
}
