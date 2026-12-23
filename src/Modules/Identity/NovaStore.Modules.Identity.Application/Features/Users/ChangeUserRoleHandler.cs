using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Application.Features.Users;

public sealed record ChangeUserRoleCommand(
    Guid TargetUserId,
    UserRole NewRole,
    Guid? ActingUserId
);

public sealed class ChangeUserRoleHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public ChangeUserRoleHandler(
        IUserRepository userRepository,
        IIdentityUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> HandleAsync(
        ChangeUserRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.ActingUserId.HasValue && command.ActingUserId.Value == command.TargetUserId)
        {
            throw new ConflictException("You cannot change your own role.");
        }

        if (!Enum.IsDefined(command.NewRole))
        {
            throw new ValidationException("Invalid user role.");
        }

        var user = await _userRepository.GetByIdAsync(
            command.TargetUserId,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User was not found.");
        }

        user.ChangeRole(command.NewRole);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}
