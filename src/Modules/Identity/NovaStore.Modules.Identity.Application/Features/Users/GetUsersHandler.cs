using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Application.Features.Users;

public sealed record GetUsersQuery(
    int Page = 1,
    int PageSize = 20,
    UserRole? Role = null,
    bool? IsActive = null,
    string? Search = null
);

public sealed class GetUsersHandler
{
    private readonly IUserRepository _userRepository;

    public GetUsersHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<PagedResult<UserDto>> HandleAsync(
        GetUsersQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Page < 1)
        {
            throw new ValidationException("Page must be at least 1.");
        }

        if (query.PageSize < 1 || query.PageSize > 100)
        {
            throw new ValidationException("Page size must be between 1 and 100.");
        }

        var filter = new UserListFilter(
            query.Page,
            query.PageSize,
            query.Role,
            query.IsActive,
            query.Search);

        var (users, totalCount) = await _userRepository.GetPagedAsync(
            filter,
            cancellationToken);

        var items = users.Select(u => u.ToDto()).ToList();

        return PagedResult<UserDto>.Create(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }
}
