using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Auth.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Username, string Email, string Password, string? FullName)
    : IRequest<Result<AuthResponse>>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().MinimumLength(3).MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9_]+$")
            .WithMessage("Username can only contain letters, numbers, and underscores.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password)
            .NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches(@"[@$!%*?&#]").WithMessage("Password must contain at least one special character.");
    }
}

public class RegisterCommandHandler(
    IUnitOfWork uow,
    ITokenService tokenService,
    IPasswordService passwordService,
    ILogger<RegisterCommandHandler> logger)
    : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await uow.Users.EmailExistsAsync(request.Email, cancellationToken))
            return Result<AuthResponse>.Failure("Email is already registered.");

        if (await uow.Users.UsernameExistsAsync(request.Username, cancellationToken))
            return Result<AuthResponse>.Failure("Username is already taken.");

        var user = new User
        {
            Username     = request.Username,
            Email        = request.Email,
            FullName     = request.FullName,
            PasswordHash = passwordService.Hash(request.Password),
            Role         = Domain.Enums.UserRole.User,
            CreatedAt    = DateTime.UtcNow
        };

        await uow.Users.AddAsync(user, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);    // flush to get user.Id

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
        logger.LogInformation("New user registered: {Username}", user.Username);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken, refreshTokenValue, DateTime.UtcNow.AddMinutes(15),
            new UserDto(user.Id, user.Username, user.Email, user.FullName, user.AvatarUrl, user.Role.ToString())));
    }
}
