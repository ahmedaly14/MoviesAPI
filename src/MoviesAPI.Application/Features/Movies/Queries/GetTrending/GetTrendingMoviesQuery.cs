using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Movies.Queries.GetTrending;

public record GetTrendingMoviesQuery(int Count = 20)
    : IRequest<Result<IEnumerable<MovieSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => $"movies:trending:{Count}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(15);
}

public class GetTrendingMoviesQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTrendingMoviesQuery, Result<IEnumerable<MovieSummaryDto>>>
{
    public async Task<Result<IEnumerable<MovieSummaryDto>>> Handle(GetTrendingMoviesQuery request, CancellationToken cancellationToken)
    {
        var movies = await uow.Movies.GetTrendingAsync(request.Count, cancellationToken);
        return Result<IEnumerable<MovieSummaryDto>>.Success(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }
}
