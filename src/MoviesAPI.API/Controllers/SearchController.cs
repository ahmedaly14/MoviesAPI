using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces.Repositories;
using AutoMapper;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Features.People.DTOs;

namespace MoviesAPI.API.Controllers;

/// <summary>Multi-entity search across movies, TV shows, and people.</summary>
[Route("api/search")]
[Tags("Search")]
public class SearchController : BaseApiController
{
    /// <summary>Search movies, TV shows, and people in one call.</summary>
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { Error = "Query parameter 'q' is required." });
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();

        var movies = await uow.Movies.SearchAsync(q, ct);
        var shows  = await uow.TvShows.SearchAsync(q, ct);

        return Ok(new
        {
            Movies  = mapper.Map<IEnumerable<MovieSummaryDto>>(movies),
            TvShows = mapper.Map<IEnumerable<TvShowSummaryDto>>(shows)
        });
    }

    /// <summary>Search movies only.</summary>
    [HttpGet("movies")]
    public async Task<IActionResult> SearchMovies([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { Error = "Query is required." });
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var movies = await uow.Movies.SearchAsync(q, ct);
        return Ok(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }

    /// <summary>Search TV shows only.</summary>
    [HttpGet("tvshows")]
    public async Task<IActionResult> SearchTvShows([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { Error = "Query is required." });
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var shows = await uow.TvShows.SearchAsync(q, ct);
        return Ok(mapper.Map<IEnumerable<TvShowSummaryDto>>(shows));
    }

    /// <summary>Search people (cast and crew).</summary>
    [HttpGet("people")]
    public async Task<IActionResult> SearchPeople([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { Error = "Query is required." });
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var people = await uow.Repository<MoviesAPI.Domain.Entities.Person>()
            .FindAsync(p => p.Name.Contains(q), ct);
        return Ok(mapper.Map<IEnumerable<PersonSummaryDto>>(people));
    }
}
