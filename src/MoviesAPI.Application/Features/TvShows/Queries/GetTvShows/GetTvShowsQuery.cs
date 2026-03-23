using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Repositories;

namespace MoviesAPI.Application.Features.TvShows.Queries.GetTvShows;

public record GetTvShowsQuery(TvShowFilter Filter) : IRequest<Result<PagedResult<TvShowSummaryDto>>>;

public class GetTvShowsQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTvShowsQuery, Result<PagedResult<TvShowSummaryDto>>>
{
    public async Task<Result<PagedResult<TvShowSummaryDto>>> Handle(GetTvShowsQuery request, CancellationToken cancellationToken)
    {
        var paged = await uow.TvShows.GetPagedTvShowsAsync(request.Filter, cancellationToken);
        var dtos = mapper.Map<IEnumerable<TvShowSummaryDto>>(paged.Items);
        return Result<PagedResult<TvShowSummaryDto>>.Success(
            PagedResult<TvShowSummaryDto>.Create(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}
