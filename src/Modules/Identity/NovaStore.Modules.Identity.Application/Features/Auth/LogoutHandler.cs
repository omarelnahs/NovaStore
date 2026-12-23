using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Interfaces;
using NovaStore.Modules.Identity.Application.Interfaces.Repositories;

namespace NovaStore.Modules.Identity.Application.Features.Auth;

public sealed record LogoutCommand(LogoutRequest Request);

public sealed class LogoutHandler
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public LogoutHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IIdentityUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        LogoutCommand command,
        CancellationToken cancellationToken = default)
    {
        var rawToken = command.Request.RefreshToken;

        if (string.IsNullOrWhiteSpace(rawToken))
            return;

        var tokenHash = _tokenService.HashRefreshToken(rawToken);

        var user = await _userRepository.GetByRefreshTokenHashAsync(
            tokenHash,
            cancellationToken);

        if (user is null)
            return;

        var existingToken = user.RefreshTokens.FirstOrDefault(
            t => string.Equals(t.TokenHash, tokenHash, StringComparison.Ordinal));

        if (existingToken is null || existingToken.IsRevoked)
            return;

        user.RevokeRefreshToken(tokenHash, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
