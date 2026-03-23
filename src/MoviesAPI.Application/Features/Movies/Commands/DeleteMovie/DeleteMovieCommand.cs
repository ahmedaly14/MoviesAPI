using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;

namespace MoviesAPI.Application.Features.Movies.Commands.DeleteMovie;

public record DeleteMovieCommand(int Id) : IRequest<Result>;

public class DeleteMovieCommandHandler(IUnitOfWork uow, ICacheService cache, ILogger<DeleteMovieCommandHandler> logger)
    : IRequestHandler<DeleteMovieCommand, Result>
{
    public async Task<Result> Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = await uow.Movies.GetByIdAsync(request.Id, cancellationToken);
        if (movie is null) return Result.NotFound($"Movie {request.Id} not found.");
        uow.Movies.Remove(movie);
        await uow.SaveChangesAsync(cancellationToken);
        cache.Remove("movies:trending:20");
        cache.Remove("movies:top-rated:20");
        logger.LogInformation("Movie soft-deleted: {MovieId}", request.Id);
        return Result.Success();
    }
}
