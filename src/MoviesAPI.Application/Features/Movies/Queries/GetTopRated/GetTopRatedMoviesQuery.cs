using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Movies.Queries.GetTopRated;

public record GetTopRatedMoviesQuery(int Count = 20)
    : IRequest<Result<IEnumerable<MovieSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => $"movies:top-rated:{Count}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}

public class GetTopRatedMoviesQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTopRatedMoviesQuery, Result<IEnumerable<MovieSummaryDto>>>
{
    public async Task<Result<IEnumerable<MovieSummaryDto>>> Handle(GetTopRatedMoviesQuery request, CancellationToken cancellationToken)
    {
        var movies = await uow.Movies.GetTopRatedAsync(request.Count, cancellationToken);
        return Result<IEnumerable<MovieSummaryDto>>.Success(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }
}
