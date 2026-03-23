using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Genres.Queries;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Interfaces.Repositories;
using AutoMapper;

namespace MoviesAPI.API.Controllers;

/// <summary>Genre browsing endpoints.</summary>
[Tags("Genres")]
public class GenresController : BaseApiController
{
    /// <summary>Get all genres (cached 12 hours).</summary>
    [HttpGet]
    public async Task<IActionResult> GetGenres(CancellationToken ct)
        => HandleResult(await Sender.Send(new GetGenresQuery(), ct));

    /// <summary>Get movies belonging to a genre.</summary>
    [HttpGet("{id:int}/movies")]
    public async Task<IActionResult> GetMoviesByGenre(int id, [FromQuery] MovieFilter filter, CancellationToken ct)
    {
        filter.GenreId = id;
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var paged = await uow.Movies.GetPagedMoviesAsync(filter, ct);
        var dtos = mapper.Map<IEnumerable<MovieSummaryDto>>(paged.Items);
        return Ok(PagedResult<MovieSummaryDto>.Create(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }

    /// <summary>Get TV shows belonging to a genre.</summary>
    [HttpGet("{id:int}/tvshows")]
    public async Task<IActionResult> GetTvShowsByGenre(int id, [FromQuery] TvShowFilter filter, CancellationToken ct)
    {
        filter.GenreId = id;
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var paged = await uow.TvShows.GetPagedTvShowsAsync(filter, ct);
        var dtos = mapper.Map<IEnumerable<TvShowSummaryDto>>(paged.Items);
        return Ok(PagedResult<TvShowSummaryDto>.Create(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}
