using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Identity.Application.Features.Auth;

public sealed record LoginCommand(LoginRequest Request);

public sealed class LoginHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public LoginHandler(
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
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var request = command.Request;

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailWithRefreshTokensAsync(
            normalizedEmail,
            cancellationToken);

        if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("User account is deactivated.");
        }

        var now = DateTime.UtcNow;
        var (accessToken, accessExpiresAt) = _tokenService.GenerateAccessToken(user);
        var (rawRefresh, refreshHash, refreshExpiresAt) = _tokenService.GenerateRefreshToken();

        user.AddRefreshToken(refreshHash, refreshExpiresAt, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            accessToken,
            accessExpiresAt,
            rawRefresh,
            refreshExpiresAt,
            user.ToDto());
    }
}
