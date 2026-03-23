using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.TvShows.Queries.GetTopRated;

public record GetTopRatedTvShowsQuery(int Count = 20)
    : IRequest<Result<IEnumerable<TvShowSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => $"tvshows:top-rated:{Count}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}

public class GetTopRatedTvShowsQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTopRatedTvShowsQuery, Result<IEnumerable<TvShowSummaryDto>>>
{
    public async Task<Result<IEnumerable<TvShowSummaryDto>>> Handle(GetTopRatedTvShowsQuery request, CancellationToken cancellationToken)
    {
        var shows = await uow.TvShows.GetTopRatedAsync(request.Count, cancellationToken);
        return Result<IEnumerable<TvShowSummaryDto>>.Success(mapper.Map<IEnumerable<TvShowSummaryDto>>(shows));
    }
}
