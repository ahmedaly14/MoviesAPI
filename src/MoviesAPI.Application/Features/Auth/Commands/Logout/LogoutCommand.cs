using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string Token) : IRequest<Result>;

public class LogoutCommandHandler(IUnitOfWork uow) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await uow.Repository<UserRefreshToken>()
            .FindOneAsync(rt => rt.Token == request.Token, cancellationToken);

        if (token is not null && token.IsActive)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            await uow.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
