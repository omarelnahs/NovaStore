using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Domain.Entities;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.UnitTests.Fakes;

internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Users.FirstOrDefault(u => u.Id == id));
    }

    public Task<User?> GetByIdWithRefreshTokensAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Users.FirstOrDefault(u => u.Id == id));
    }

    public Task<User?> GetByEmailWithRefreshTokensAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return Task.FromResult(Users.FirstOrDefault(u => u.Email == normalized));
    }

    public Task<User?> GetByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        var normalized = tokenHash.Trim();
        return Task.FromResult(Users.FirstOrDefault(u =>
            u.RefreshTokens.Any(t => string.Equals(t.TokenHash, normalized, StringComparison.Ordinal))));
    }

    public Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedAsync(
        UserListFilter filter,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<User> query = Users;

        if (filter.Role.HasValue)
        {
            query = query.Where(u => u.Role == filter.Role.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(u =>
                u.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.LastName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var list = query.ToList();
        var totalCount = list.Count;

        IReadOnlyList<User> page = list
            .OrderByDescending(u => u.CreatedAtUtc)
            .ThenBy(u => u.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return Task.FromResult((page, totalCount));
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return Task.FromResult(Users.Any(u => u.Email == normalized));
    }

    public Task<bool> AnyAdminExistsAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Users.Any(u => u.Role == UserRole.Admin));
    }

    public Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }
}
