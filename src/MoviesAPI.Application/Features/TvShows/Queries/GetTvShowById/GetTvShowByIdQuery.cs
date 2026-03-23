using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.TvShows.Queries.GetTvShowById;

public record GetTvShowByIdQuery(int Id) : IRequest<Result<TvShowDetailDto>>;

public class GetTvShowByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetTvShowByIdQuery, Result<TvShowDetailDto>>
{
    public async Task<Result<TvShowDetailDto>> Handle(GetTvShowByIdQuery request, CancellationToken cancellationToken)
    {
        var show = await uow.TvShows.GetTvShowDetailAsync(request.Id, cancellationToken);
        if (show is null) return Result<TvShowDetailDto>.NotFound($"TV show {request.Id} not found.");
        return Result<TvShowDetailDto>.Success(mapper.Map<TvShowDetailDto>(show));
    }
}
