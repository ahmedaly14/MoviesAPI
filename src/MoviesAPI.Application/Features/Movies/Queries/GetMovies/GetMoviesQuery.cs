using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Repositories;

namespace MoviesAPI.Application.Features.Movies.Queries.GetMovies;

public record GetMoviesQuery(MovieFilter Filter) : IRequest<Result<PagedResult<MovieSummaryDto>>>;

public class GetMoviesQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetMoviesQuery, Result<PagedResult<MovieSummaryDto>>>
{
    public async Task<Result<PagedResult<MovieSummaryDto>>> Handle(GetMoviesQuery request, CancellationToken cancellationToken)
    {
        var paged = await uow.Movies.GetPagedMoviesAsync(request.Filter, cancellationToken);
        var dtos = mapper.Map<IEnumerable<MovieSummaryDto>>(paged.Items);
        return Result<PagedResult<MovieSummaryDto>>.Success(
            PagedResult<MovieSummaryDto>.Create(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}
