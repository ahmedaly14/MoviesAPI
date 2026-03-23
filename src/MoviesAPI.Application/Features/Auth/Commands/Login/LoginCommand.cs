using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Auth.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler(
    IUnitOfWork uow,
    ITokenService tokenService,
    IPasswordService passwordService,
    ILogger<LoginCommandHandler> logger)
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await uow.Users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !passwordService.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("Invalid email or password.", 401);

        // Revoke existing active tokens
        var userWithTokens = await uow.Users.GetUserWithRefreshTokensAsync(user.Id, cancellationToken);
        if (userWithTokens is not null)
        {
            foreach (var old in userWithTokens.RefreshTokens.Where(t => t.IsActive))
            {
                old.IsRevoked = true;
                old.RevokedAt = DateTime.UtcNow;
            }
        }

        var refreshTokenValue = tokenService.GenerateRefreshToken();
        var refreshToken = new UserRefreshToken
        {
            UserId    = user.Id,
            Token     = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        await uow.Repository<UserRefreshToken>().AddAsync(refreshToken, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        var accessToken = tokenService.GenerateAccessToken(user);
        logger.LogInformation("User logged in: {Username}", user.Username);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken, refreshTokenValue, DateTime.UtcNow.AddMinutes(15),
            new UserDto(user.Id, user.Username, user.Email, user.FullName, user.AvatarUrl, user.Role.ToString())));
    }
}
