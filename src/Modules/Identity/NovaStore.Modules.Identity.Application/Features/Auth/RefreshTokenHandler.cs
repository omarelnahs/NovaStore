using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Identity.Application.Features.Auth;

public sealed record RefreshTokenCommand(RefreshTokenRequest Request);

public sealed class RefreshTokenHandler
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public RefreshTokenHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IIdentityUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseDto> HandleAsync(
        RefreshTokenCommand command,
        CancellationToken cancellationToken = default)
    {
        var rawToken = command.Request.RefreshToken;

        if (string.IsNullOrWhiteSpace(rawToken))
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        var tokenHash = _tokenService.HashRefreshToken(rawToken);

        var user = await _userRepository.GetByRefreshTokenHashAsync(
            tokenHash,
            cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        var existingToken = user.RefreshTokens.FirstOrDefault(
            t => string.Equals(t.TokenHash, tokenHash, StringComparison.Ordinal));

        var now = DateTime.UtcNow;

        if (existingToken is null || !existingToken.IsActive(now))
        {
            throw new UnauthorizedException("Refresh token is expired or revoked.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("User account is deactivated.");
        }

        var (accessToken, accessExpiresAt) = _tokenService.GenerateAccessToken(user);
        var (newRawRefresh, newRefreshHash, newRefreshExpiresAt) = _tokenService.GenerateRefreshToken();

        user.RevokeRefreshToken(tokenHash, now, replacedByTokenHash: newRefreshHash);
        user.AddRefreshToken(newRefreshHash, newRefreshExpiresAt, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto(
            accessToken,
            accessExpiresAt,
            newRawRefresh,
            newRefreshExpiresAt,
            user.ToDto());
    }
}
