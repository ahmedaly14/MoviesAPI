using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.Movies.Commands.UpdateMovie;

public record UpdateMovieCommand(
    int Id, string Title, string? OriginalTitle, string? Overview, string? Tagline,
    DateOnly? ReleaseDate, int? Runtime, decimal? Budget, decimal? Revenue,
    MovieStatus Status, string? PosterUrl, string? BackdropUrl, string? TrailerUrl,
    string? ImdbId, int? TmdbId, bool IsAdult, int? LanguageId, List<int> GenreIds
) : IRequest<Result<MovieDetailDto>>;

public class UpdateMovieCommandValidator : AbstractValidator<UpdateMovieCommand>
{
    public UpdateMovieCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Overview).MaximumLength(5000);
        RuleFor(x => x.Runtime).GreaterThan(0).When(x => x.Runtime.HasValue);
        RuleFor(x => x.ImdbId).Matches(@"^tt\d{7,8}$").When(x => !string.IsNullOrEmpty(x.ImdbId))
            .WithMessage("IMDB ID must be in format tt1234567.");
    }
}

public class UpdateMovieCommandHandler(IUnitOfWork uow, IMapper mapper, ICacheService cache, ILogger<UpdateMovieCommandHandler> logger)
    : IRequestHandler<UpdateMovieCommand, Result<MovieDetailDto>>
{
    public async Task<Result<MovieDetailDto>> Handle(UpdateMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = await uow.Movies.GetMovieDetailAsync(request.Id, cancellationToken);
        if (movie is null) return Result<MovieDetailDto>.NotFound($"Movie {request.Id} not found.");

        movie.Title = request.Title;
        movie.OriginalTitle = request.OriginalTitle;
        movie.Overview = request.Overview;
        movie.Tagline = request.Tagline;
        movie.ReleaseDate = request.ReleaseDate;
        movie.Runtime = request.Runtime;
        movie.Budget = request.Budget;
        movie.Revenue = request.Revenue;
        movie.Status = request.Status;
        movie.PosterUrl = request.PosterUrl;
        movie.BackdropUrl = request.BackdropUrl;
        movie.TrailerUrl = request.TrailerUrl;
        movie.ImdbId = request.ImdbId;
        movie.TmdbId = request.TmdbId;
        movie.IsAdult = request.IsAdult;
        movie.LanguageId = request.LanguageId;

        if (request.GenreIds.Count > 0)
        {
            var genres = (await uow.Repository<Genre>().FindAsync(g => request.GenreIds.Contains(g.Id), cancellationToken)).ToList();
            movie.Genres = genres;
        }
        else
        {
            movie.Genres = [];
        }

        uow.Movies.Update(movie);
        await uow.SaveChangesAsync(cancellationToken);

        cache.Remove($"movies:trending:20");
        cache.Remove($"movies:top-rated:20");

        logger.LogInformation("Movie updated: {MovieId}", movie.Id);
        var updated = await uow.Movies.GetMovieDetailAsync(movie.Id, cancellationToken);
        return Result<MovieDetailDto>.Success(mapper.Map<MovieDetailDto>(updated!));
    }
}
