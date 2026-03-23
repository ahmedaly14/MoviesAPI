using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.Commands.CreateMovie;
using MoviesAPI.Application.Features.Movies.Commands.DeleteMovie;
using MoviesAPI.Application.Features.Movies.Commands.UpdateMovie;
using MoviesAPI.Application.Features.Movies.Queries.GetMovieById;
using MoviesAPI.Application.Features.Movies.Queries.GetMovies;
using MoviesAPI.Application.Features.Movies.Queries.GetSimilar;
using MoviesAPI.Application.Features.Movies.Queries.GetTopRated;
using MoviesAPI.Application.Features.Movies.Queries.GetTrending;
using MoviesAPI.Application.Features.Movies.Queries.GetUpcoming;
using MoviesAPI.Application.Features.Reviews.Queries.GetReviews;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.API.Controllers;

/// <summary>Manages movie resources.</summary>
[Tags("Movies")]
public class MoviesController : BaseApiController
{
    /// <summary>Get a paginated, filterable list of movies.</summary>
    [HttpGet]
    public async Task<IActionResult> GetMovies([FromQuery] MovieFilter filter, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetMoviesQuery(filter), ct));

    /// <summary>Get full movie details including cast, crew and genres.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovie(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetMovieByIdQuery(id), ct));

    /// <summary>Get cast for a movie.</summary>
    [HttpGet("{id:int}/cast")]
    public async Task<IActionResult> GetMovieCast(int id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetMovieByIdQuery(id), ct);
        if (!result.IsSuccess) return HandleResult(result);
        return Ok(result.Value!.TopCast);
    }

    /// <summary>Get crew for a movie.</summary>
    [HttpGet("{id:int}/crew")]
    public async Task<IActionResult> GetMovieCrew(int id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetMovieByIdQuery(id), ct);
        if (!result.IsSuccess) return HandleResult(result);
        return Ok(result.Value!.KeyCrew);
    }

    /// <summary>Get paginated reviews for a movie.</summary>
    [HttpGet("{id:int}/reviews")]
    public async Task<IActionResult> GetMovieReviews(int id, [FromQuery] PaginationParams pagination, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetReviewsQuery(MediaType.Movie, id, pagination), ct));

    /// <summary>Get similar movies.</summary>
    [HttpGet("{id:int}/similar")]
    public async Task<IActionResult> GetSimilarMovies(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetSimilarMoviesQuery(id), ct));

    /// <summary>Get trending movies (cached 15 min).</summary>
    [HttpGet("trending")]
    public async Task<IActionResult> GetTrending([FromQuery] int count = 20, CancellationToken ct = default)
        => HandleResult(await Sender.Send(new GetTrendingMoviesQuery(count), ct));

    /// <summary>Get top-rated movies (cached 30 min).</summary>
    [HttpGet("top-rated")]
    public async Task<IActionResult> GetTopRated([FromQuery] int count = 20, CancellationToken ct = default)
        => HandleResult(await Sender.Send(new GetTopRatedMoviesQuery(count), ct));

    /// <summary>Get upcoming movie releases.</summary>
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming(CancellationToken ct)
        => HandleResult(await Sender.Send(new GetUpcomingMoviesQuery(), ct));

    /// <summary>Create a new movie. [Admin only]</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieCommand command, CancellationToken ct)
    {
        var result = await Sender.Send(command, ct);
        if (!result.IsSuccess) return HandleResult(result);
        return CreatedAtAction(nameof(GetMovie), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Update an existing movie. [Admin only]</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateMovie(int id, [FromBody] UpdateMovieCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest(new { Error = "Route id and body id do not match." });
        return HandleResult(await Sender.Send(command, ct));
    }

    /// <summary>Soft-delete a movie. [Admin only]</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteMovie(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new DeleteMovieCommand(id), ct));
}
