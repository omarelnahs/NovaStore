using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Identity.Application.Features.Users;

public sealed record ChangeUserStatusCommand(
    Guid TargetUserId,
    bool IsActive,
    Guid? ActingUserId
);

public sealed class ChangeUserStatusHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public ChangeUserStatusHandler(
        IUserRepository userRepository,
        IIdentityUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> HandleAsync(
        ChangeUserStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.ActingUserId.HasValue &&
            command.ActingUserId.Value == command.TargetUserId &&
            !command.IsActive)
        {
            throw new ConflictException("You cannot deactivate your own account.");
        }

        var user = await _userRepository.GetByIdWithRefreshTokensAsync(
            command.TargetUserId,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User was not found.");
        }

        if (command.IsActive)
        {
            user.Activate();
        }
        else
        {
            user.Deactivate(DateTime.UtcNow);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}
