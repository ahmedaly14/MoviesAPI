using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Movies.Queries.GetMovieById;

public record GetMovieByIdQuery(int Id) : IRequest<Result<MovieDetailDto>>;

public class GetMovieByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetMovieByIdQuery, Result<MovieDetailDto>>
{
    public async Task<Result<MovieDetailDto>> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
    {
        var movie = await uow.Movies.GetMovieDetailAsync(request.Id, cancellationToken);
        if (movie is null)
            return Result<MovieDetailDto>.NotFound($"Movie with ID {request.Id} was not found.");
        return Result<MovieDetailDto>.Success(mapper.Map<MovieDetailDto>(movie));
    }
}
