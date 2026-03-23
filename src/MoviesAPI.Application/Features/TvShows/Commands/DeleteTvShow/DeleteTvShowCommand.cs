using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;

namespace MoviesAPI.Application.Features.TvShows.Commands.DeleteTvShow;

public record DeleteTvShowCommand(int Id) : IRequest<Result>;

public class DeleteTvShowCommandHandler(IUnitOfWork uow, ICacheService cache, ILogger<DeleteTvShowCommandHandler> logger)
    : IRequestHandler<DeleteTvShowCommand, Result>
{
    public async Task<Result> Handle(DeleteTvShowCommand request, CancellationToken cancellationToken)
    {
        var show = await uow.TvShows.GetByIdAsync(request.Id, cancellationToken);
        if (show is null) return Result.NotFound($"TV show {request.Id} not found.");
        uow.TvShows.Remove(show);
        await uow.SaveChangesAsync(cancellationToken);
        cache.Remove("tvshows:trending:20");
        logger.LogInformation("TvShow soft-deleted: {TvShowId}", request.Id);
        return Result.Success();
    }
}
