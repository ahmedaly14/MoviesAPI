using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Movies.Queries.GetUpcoming;

public record GetUpcomingMoviesQuery()
    : IRequest<Result<IEnumerable<MovieSummaryDto>>>, ICacheableQuery
{
    public string CacheKey => "movies:upcoming";
    public TimeSpan? CacheDuration => TimeSpan.FromHours(1);
}

public class GetUpcomingMoviesQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetUpcomingMoviesQuery, Result<IEnumerable<MovieSummaryDto>>>
{
    public async Task<Result<IEnumerable<MovieSummaryDto>>> Handle(GetUpcomingMoviesQuery request, CancellationToken cancellationToken)
    {
        var movies = await uow.Movies.GetUpcomingAsync(cancellationToken);
        return Result<IEnumerable<MovieSummaryDto>>.Success(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }
}
