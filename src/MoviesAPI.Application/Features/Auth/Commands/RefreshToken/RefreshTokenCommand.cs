using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Auth.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;

// Namespace deliberately uses "RotateToken" to avoid collision with
// the MoviesAPI.Domain.Entities.UserRefreshToken class name.
namespace MoviesAPI.Application.Features.Auth.Commands.RotateToken;

public record RefreshTokenCommand(string Token) : IRequest<Result<AuthResponse>>;

public class RefreshTokenCommandHandler(IUnitOfWork uow, ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existing = await uow.Repository<UserRefreshToken>()
            .FindOneAsync(rt => rt.Token == request.Token, cancellationToken);

        if (existing is null || !existing.IsActive)
            return Result<AuthResponse>.Failure("Invalid or expired refresh token.", 401);

        var user = await uow.Users.GetUserWithRefreshTokensAsync(existing.UserId, cancellationToken);
        if (user is null)
            return Result<AuthResponse>.Failure("User not found.", 401);

        // Rotate token
        existing.IsRevoked      = true;
        existing.RevokedAt      = DateTime.UtcNow;
        var newValue            = tokenService.GenerateRefreshToken();
        existing.ReplacedByToken = newValue;

        var newToken = new UserRefreshToken
        {
            UserId    = user.Id,
            Token     = newValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        await uow.Repository<UserRefreshToken>().AddAsync(newToken, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        var accessToken = tokenService.GenerateAccessToken(user);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken, newValue, DateTime.UtcNow.AddMinutes(15),
            new UserDto(user.Id, user.Username, user.Email, user.FullName, user.AvatarUrl, user.Role.ToString())));
    }
}
