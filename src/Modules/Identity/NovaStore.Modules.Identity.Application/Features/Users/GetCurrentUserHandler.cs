using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Identity.Application.Features.Users;

public sealed record GetCurrentUserQuery(Guid UserId);

public sealed class GetCurrentUserHandler
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> HandleAsync(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(query.UserId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User was not found.");
        }

        return user.ToDto();
    }
}
