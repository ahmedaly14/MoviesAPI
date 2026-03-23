using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Features.People.DTOs;
using MoviesAPI.Application.Features.People.Queries;
using MoviesAPI.Application.Features.TvShows.DTOs;
using AutoMapper;

namespace MoviesAPI.API.Controllers;

/// <summary>Person (cast and crew) endpoints.</summary>
[Tags("People")]
public class PeopleController : BaseApiController
{
    /// <summary>Get person details.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPerson(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetPersonByIdQuery(id), ct));

    /// <summary>Get movies a person appeared in or worked on.</summary>
    [HttpGet("{id:int}/movies")]
    public async Task<IActionResult> GetPersonMovies(int id, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var movies = await uow.Movies.FindAsync(m => m.Cast.Any(c => c.PersonId == id) || m.Crew.Any(c => c.PersonId == id), ct);
        return Ok(mapper.Map<IEnumerable<MovieSummaryDto>>(movies));
    }

    /// <summary>Get TV shows a person appeared in or worked on.</summary>
    [HttpGet("{id:int}/tvshows")]
    public async Task<IActionResult> GetPersonTvShows(int id, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var shows = await uow.TvShows.FindAsync(t => t.Cast.Any(c => c.PersonId == id) || t.Crew.Any(c => c.PersonId == id), ct);
        return Ok(mapper.Map<IEnumerable<TvShowSummaryDto>>(shows));
    }
}
