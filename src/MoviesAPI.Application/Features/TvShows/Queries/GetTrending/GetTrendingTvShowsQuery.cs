using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.TvShows.Queries.GetTrending;

public record GetTrendingTvShowsQuery(int Count = 20)
    : IRequest<Result<IEnumerable<TvShowSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => $"tvshows:trending:{Count}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(15);
}

public class GetTrendingTvShowsQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTrendingTvShowsQuery, Result<IEnumerable<TvShowSummaryDto>>>
{
    public async Task<Result<IEnumerable<TvShowSummaryDto>>> Handle(GetTrendingTvShowsQuery request, CancellationToken cancellationToken)
    {
        var shows = await uow.TvShows.GetTrendingAsync(request.Count, cancellationToken);
        return Result<IEnumerable<TvShowSummaryDto>>.Success(mapper.Map<IEnumerable<TvShowSummaryDto>>(shows));
    }
}
