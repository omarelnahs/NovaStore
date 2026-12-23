using NovaStore.Modules.Identity.Domain.Entities;

namespace NovaStore.Modules.Identity.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdWithRefreshTokensAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<User?> GetByEmailWithRefreshTokensAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<User?> GetByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedAsync(
        UserListFilter filter,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAdminExistsAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);
}
