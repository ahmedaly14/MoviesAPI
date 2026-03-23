using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Reviews.Queries.GetReviews;
using MoviesAPI.Application.Features.TvShows.Commands.CreateTvShow;
using MoviesAPI.Application.Features.TvShows.Commands.DeleteTvShow;
using MoviesAPI.Application.Features.TvShows.Commands.UpdateTvShow;
using MoviesAPI.Application.Features.TvShows.Queries.GetAiringToday;
using MoviesAPI.Application.Features.TvShows.Queries.GetTopRated;
using MoviesAPI.Application.Features.TvShows.Queries.GetTrending;
using MoviesAPI.Application.Features.TvShows.Queries.GetTvShowById;
using MoviesAPI.Application.Features.TvShows.Queries.GetTvShows;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Enums;
using MoviesAPI.Application.Features.TvShows.DTOs;
using AutoMapper;

namespace MoviesAPI.API.Controllers;

/// <summary>Manages TV show resources.</summary>
[Route("api/tvshows")]
[Tags("TV Shows")]
public class TvShowsController : BaseApiController
{
    /// <summary>Get a paginated list of TV shows.</summary>
    [HttpGet]
    public async Task<IActionResult> GetTvShows([FromQuery] TvShowFilter filter, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetTvShowsQuery(filter), ct));

    /// <summary>Get TV show details with seasons and top cast.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTvShow(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetTvShowByIdQuery(id), ct));

    /// <summary>Get all seasons for a TV show.</summary>
    [HttpGet("{id:int}/seasons")]
    public async Task<IActionResult> GetSeasons(int id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetTvShowByIdQuery(id), ct);
        if (!result.IsSuccess) return HandleResult(result);
        return Ok(result.Value!.Seasons);
    }

    /// <summary>Get a specific season with its episodes.</summary>
    [HttpGet("{id:int}/seasons/{seasonNumber:int}")]
    public async Task<IActionResult> GetSeason(int id, int seasonNumber, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var season = await uow.TvShows.GetSeasonWithEpisodesAsync(id, seasonNumber, ct);
        if (season is null) return NotFound(new { Error = $"Season {seasonNumber} not found for show {id}." });
        return Ok(mapper.Map<SeasonDetailDto>(season));
    }

    /// <summary>Get a specific episode.</summary>
    [HttpGet("{id:int}/seasons/{seasonNumber:int}/episodes/{episodeNumber:int}")]
    public async Task<IActionResult> GetEpisode(int id, int seasonNumber, int episodeNumber, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var episode = await uow.TvShows.GetEpisodeAsync(id, seasonNumber, episodeNumber, ct);
        if (episode is null) return NotFound(new { Error = $"Episode {episodeNumber} not found." });
        return Ok(mapper.Map<EpisodeDto>(episode));
    }

    /// <summary>Get full cast for a TV show.</summary>
    [HttpGet("{id:int}/cast")]
    public async Task<IActionResult> GetCast(int id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetTvShowByIdQuery(id), ct);
        if (!result.IsSuccess) return HandleResult(result);
        return Ok(result.Value!.TopCast);
    }

    /// <summary>Get paginated reviews for a TV show.</summary>
    [HttpGet("{id:int}/reviews")]
    public async Task<IActionResult> GetReviews(int id, [FromQuery] PaginationParams pagination, CancellationToken ct)
        => HandleResult(await Sender.Send(new GetReviewsQuery(MediaType.TvShow, id, pagination), ct));

    /// <summary>Get trending TV shows.</summary>
    [HttpGet("trending")]
    public async Task<IActionResult> GetTrending([FromQuery] int count = 20, CancellationToken ct = default)
        => HandleResult(await Sender.Send(new GetTrendingTvShowsQuery(count), ct));

    /// <summary>Get top-rated TV shows.</summary>
    [HttpGet("top-rated")]
    public async Task<IActionResult> GetTopRated([FromQuery] int count = 20, CancellationToken ct = default)
        => HandleResult(await Sender.Send(new GetTopRatedTvShowsQuery(count), ct));

    /// <summary>Get shows airing today.</summary>
    [HttpGet("airing-today")]
    public async Task<IActionResult> GetAiringToday(CancellationToken ct)
        => HandleResult(await Sender.Send(new GetAiringTodayQuery(), ct));

    /// <summary>Create a TV show. [Admin only]</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateTvShow([FromBody] CreateTvShowCommand command, CancellationToken ct)
    {
        var result = await Sender.Send(command, ct);
        if (!result.IsSuccess) return HandleResult(result);
        return CreatedAtAction(nameof(GetTvShow), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Update a TV show. [Admin only]</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateTvShow(int id, [FromBody] UpdateTvShowCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest(new { Error = "Route id and body id do not match." });
        return HandleResult(await Sender.Send(command, ct));
    }

    /// <summary>Soft-delete a TV show. [Admin only]</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteTvShow(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new DeleteTvShowCommand(id), ct));
}
