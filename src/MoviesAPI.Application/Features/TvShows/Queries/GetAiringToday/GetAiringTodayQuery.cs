using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.TvShows.Queries.GetAiringToday;

public record GetAiringTodayQuery()
    : IRequest<Result<IEnumerable<TvShowSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => "tvshows:airing-today";
    public TimeSpan? CacheDuration => TimeSpan.FromHours(1);
}

public class GetAiringTodayQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetAiringTodayQuery, Result<IEnumerable<TvShowSummaryDto>>>
{
    public async Task<Result<IEnumerable<TvShowSummaryDto>>> Handle(GetAiringTodayQuery request, CancellationToken cancellationToken)
    {
        var shows = await uow.TvShows.GetAiringTodayAsync(cancellationToken);
        return Result<IEnumerable<TvShowSummaryDto>>.Success(mapper.Map<IEnumerable<TvShowSummaryDto>>(shows));
    }
}
