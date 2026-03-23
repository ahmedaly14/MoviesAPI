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

namespace MoviesAPI.Application.Features.Movies.Commands.CreateMovie;

public record CreateMovieCommand(
    string Title, string? OriginalTitle, string? Overview, string? Tagline,
    DateOnly? ReleaseDate, int? Runtime, decimal? Budget, decimal? Revenue,
    MovieStatus Status, string? PosterUrl, string? BackdropUrl, string? TrailerUrl,
    string? ImdbId, int? TmdbId, bool IsAdult, int? LanguageId, List<int> GenreIds
) : IRequest<Result<MovieDetailDto>>;

public class CreateMovieCommandValidator : AbstractValidator<CreateMovieCommand>
{
    public CreateMovieCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Overview).MaximumLength(5000);
        RuleFor(x => x.Runtime).GreaterThan(0).When(x => x.Runtime.HasValue);
        RuleFor(x => x.Budget).GreaterThanOrEqualTo(0).When(x => x.Budget.HasValue);
        RuleFor(x => x.Revenue).GreaterThanOrEqualTo(0).When(x => x.Revenue.HasValue);
        RuleFor(x => x.ImdbId).Matches(@"^tt\d{7,8}$").When(x => !string.IsNullOrEmpty(x.ImdbId))
            .WithMessage("IMDB ID must be in format tt1234567.");
        RuleFor(x => x.GenreIds).NotNull();
    }
}

public class CreateMovieCommandHandler(IUnitOfWork uow, IMapper mapper, ICacheService cache, ILogger<CreateMovieCommandHandler> logger)
    : IRequestHandler<CreateMovieCommand, Result<MovieDetailDto>>
{
    public async Task<Result<MovieDetailDto>> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.ImdbId))
        {
            var exists = await uow.Movies.ExistsAsync(m => m.ImdbId == request.ImdbId, cancellationToken);
            if (exists) return Result<MovieDetailDto>.Failure($"A movie with IMDB ID '{request.ImdbId}' already exists.");
        }

        var movie = new Movie
        {
            Title = request.Title, OriginalTitle = request.OriginalTitle, Overview = request.Overview,
            Tagline = request.Tagline, ReleaseDate = request.ReleaseDate, Runtime = request.Runtime,
            Budget = request.Budget, Revenue = request.Revenue, Status = request.Status,
            PosterUrl = request.PosterUrl, BackdropUrl = request.BackdropUrl, TrailerUrl = request.TrailerUrl,
            ImdbId = request.ImdbId, TmdbId = request.TmdbId, IsAdult = request.IsAdult, LanguageId = request.LanguageId
        };

        if (request.GenreIds.Count > 0)
        {
            var genres = (await uow.Repository<Genre>().FindAsync(g => request.GenreIds.Contains(g.Id), cancellationToken)).ToList();
            movie.Genres = genres;
        }

        await uow.Movies.AddAsync(movie, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        cache.Remove("movies:trending:20");
        cache.Remove("movies:top-rated:20");

        logger.LogInformation("Movie created: {MovieId} - {Title}", movie.Id, movie.Title);

        var created = await uow.Movies.GetMovieDetailAsync(movie.Id, cancellationToken);
        return Result<MovieDetailDto>.Success(mapper.Map<MovieDetailDto>(created!));
    }
}
