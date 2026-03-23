using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.TvShows.Commands.CreateTvShow;

public record CreateTvShowCommand(
    string Name, string? OriginalName, string? Overview,
    DateOnly? FirstAirDate, DateOnly? LastAirDate,
    TvShowStatus Status, TvShowType Type,
    int? EpisodeRuntime, string? PosterUrl, string? BackdropUrl,
    bool InProduction, int? LanguageId, List<int> GenreIds
) : IRequest<Result<TvShowDetailDto>>;

public class CreateTvShowCommandValidator : AbstractValidator<CreateTvShowCommand>
{
    public CreateTvShowCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Overview).MaximumLength(5000);
        RuleFor(x => x.EpisodeRuntime).GreaterThan(0).When(x => x.EpisodeRuntime.HasValue);
        RuleFor(x => x.GenreIds).NotNull();
    }
}

public class CreateTvShowCommandHandler(IUnitOfWork uow, IMapper mapper, ICacheService cache, ILogger<CreateTvShowCommandHandler> logger)
    : IRequestHandler<CreateTvShowCommand, Result<TvShowDetailDto>>
{
    public async Task<Result<TvShowDetailDto>> Handle(CreateTvShowCommand request, CancellationToken cancellationToken)
    {
        var show = new TvShow
        {
            Name = request.Name, OriginalName = request.OriginalName, Overview = request.Overview,
            FirstAirDate = request.FirstAirDate, LastAirDate = request.LastAirDate,
            Status = request.Status, Type = request.Type,
            EpisodeRuntime = request.EpisodeRuntime, PosterUrl = request.PosterUrl,
            BackdropUrl = request.BackdropUrl, InProduction = request.InProduction,
            LanguageId = request.LanguageId
        };

        if (request.GenreIds.Count > 0)
        {
            var genres = (await uow.Repository<Genre>().FindAsync(g => request.GenreIds.Contains(g.Id), cancellationToken)).ToList();
            show.Genres = genres;
        }

        await uow.TvShows.AddAsync(show, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        cache.Remove("tvshows:trending:20");

        logger.LogInformation("TvShow created: {TvShowId} - {Name}", show.Id, show.Name);
        var created = await uow.TvShows.GetTvShowDetailAsync(show.Id, cancellationToken);
        return Result<TvShowDetailDto>.Success(mapper.Map<TvShowDetailDto>(created!));
    }
}
