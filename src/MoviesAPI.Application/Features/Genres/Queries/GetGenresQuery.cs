using AutoMapper;
using MediatR;
using MoviesAPI.Application.Behaviors;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Genres.Queries;

public record GetGenresQuery() : IRequest<Result<IEnumerable<MoviesAPI.Application.Mappings.GenreDto>>>, ICacheableQuery
{
    public string CacheKey => "genres:all";
    public TimeSpan? CacheDuration => TimeSpan.FromHours(12);
}

public class GetGenresQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetGenresQuery, Result<IEnumerable<MoviesAPI.Application.Mappings.GenreDto>>>
{
    public async Task<Result<IEnumerable<MoviesAPI.Application.Mappings.GenreDto>>> Handle(GetGenresQuery request, CancellationToken cancellationToken)
    {
        var genres = await uow.Repository<Genre>().GetAllAsync(cancellationToken);
        return Result<IEnumerable<MoviesAPI.Application.Mappings.GenreDto>>.Success(
            mapper.Map<IEnumerable<MoviesAPI.Application.Mappings.GenreDto>>(genres));
    }
}
