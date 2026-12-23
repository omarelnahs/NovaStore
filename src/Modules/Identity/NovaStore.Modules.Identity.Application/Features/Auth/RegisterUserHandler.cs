using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;
using NovaStore.Modules.Identity.Application.Validation;
using NovaStore.Modules.Identity.Domain.Entities;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Application.Features.Auth;

public sealed record RegisterUserCommand(RegisterRequest Request);

public sealed class RegisterUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IIdentityUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseDto> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        PasswordValidator.Validate(request.Password);

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _userRepository.ExistsByEmailAsync(
            normalizedEmail,
            cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = new User(
            normalizedEmail,
            passwordHash,
            request.FirstName,
            request.LastName,
            UserRole.Customer);

        var now = DateTime.UtcNow;
        var (accessToken, accessExpiresAt) = _tokenService.GenerateAccessToken(user);
        var (rawRefresh, refreshHash, refreshExpiresAt) = _tokenService.GenerateRefreshToken();

        user.AddRefreshToken(refreshHash, refreshExpiresAt, now);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            accessToken,
            accessExpiresAt,
            rawRefresh,
            refreshExpiresAt,
            user.ToDto());
    }
}
