using AutoMapper;
using FluentValidation;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.TvShows.Commands.UpdateTvShow;

public record UpdateTvShowCommand(
    int Id, string Name, string? OriginalName, string? Overview,
    DateOnly? FirstAirDate, DateOnly? LastAirDate,
    TvShowStatus Status, TvShowType Type,
    int? EpisodeRuntime, string? PosterUrl, string? BackdropUrl,
    bool InProduction, int? LanguageId, List<int> GenreIds
) : IRequest<Result<TvShowDetailDto>>;

public class UpdateTvShowCommandValidator : AbstractValidator<UpdateTvShowCommand>
{
    public UpdateTvShowCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(500);
    }
}

public class UpdateTvShowCommandHandler(IUnitOfWork uow, IMapper mapper, ICacheService cache)
    : IRequestHandler<UpdateTvShowCommand, Result<TvShowDetailDto>>
{
    public async Task<Result<TvShowDetailDto>> Handle(UpdateTvShowCommand request, CancellationToken cancellationToken)
    {
        var show = await uow.TvShows.GetTvShowDetailAsync(request.Id, cancellationToken);
        if (show is null) return Result<TvShowDetailDto>.NotFound($"TV show {request.Id} not found.");

        show.Name = request.Name; show.OriginalName = request.OriginalName;
        show.Overview = request.Overview; show.FirstAirDate = request.FirstAirDate;
        show.LastAirDate = request.LastAirDate; show.Status = request.Status;
        show.Type = request.Type; show.EpisodeRuntime = request.EpisodeRuntime;
        show.PosterUrl = request.PosterUrl; show.BackdropUrl = request.BackdropUrl;
        show.InProduction = request.InProduction; show.LanguageId = request.LanguageId;

        if (request.GenreIds.Count > 0)
        {
            var genres = (await uow.Repository<Genre>().FindAsync(g => request.GenreIds.Contains(g.Id), cancellationToken)).ToList();
            show.Genres = genres;
        }

        uow.TvShows.Update(show);
        await uow.SaveChangesAsync(cancellationToken);
        cache.Remove("tvshows:trending:20");

        var updated = await uow.TvShows.GetTvShowDetailAsync(show.Id, cancellationToken);
        return Result<TvShowDetailDto>.Success(mapper.Map<TvShowDetailDto>(updated!));
    }
}
