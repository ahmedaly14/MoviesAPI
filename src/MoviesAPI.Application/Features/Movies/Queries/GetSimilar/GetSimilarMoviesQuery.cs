using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Movies.Queries.GetSimilar;

public record GetSimilarMoviesQuery(int MovieId, int Count = 10) : IRequest<Result<IEnumerable<MovieSummaryDto>>>;

public class GetSimilarMoviesQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetSimilarMoviesQuery, Result<IEnumerable<MovieSummaryDto>>>
{
    public async Task<Result<IEnumerable<MovieSummaryDto>>> Handle(GetSimilarMoviesQuery request, CancellationToken cancellationToken)
    {
        var movie = await uow.Movies.GetByIdAsync(request.MovieId, cancellationToken);
        if (movie is null) return Result<IEnumerable<MovieSummaryDto>>.NotFound($"Movie {request.MovieId} not found.");
        var movies = await uow.Movies.GetSimilarAsync(request.MovieId, request.Count, cancellationToken);
        return Result<IEnumerable<MovieSummaryDto>>.Success(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }
}
