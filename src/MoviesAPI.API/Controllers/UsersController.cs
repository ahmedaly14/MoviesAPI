using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Reviews.Queries.GetReviews;
using MoviesAPI.Application.Features.Users.DTOs;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;
using AutoMapper;

namespace MoviesAPI.API.Controllers;

/// <summary>Authenticated user profile and personal data.</summary>
[Route("api/users")]
[Tags("Users")]
[Authorize]
public class UsersController : BaseApiController
{
    /// <summary>Get the current user's profile.</summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var user = await uow.Users.GetByIdAsync(GetCurrentUserId(), ct);
        if (user is null) return NotFound();
        return Ok(new UserProfileDto(user.Id, user.Username, user.Email, user.FullName, user.AvatarUrl, user.Role.ToString(), user.CreatedAt));
    }

    /// <summary>Update the current user's profile.</summary>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var user = await uow.Users.GetByIdAsync(GetCurrentUserId(), ct);
        if (user is null) return NotFound();
        user.FullName = request.FullName;
        user.AvatarUrl = request.AvatarUrl;
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);
        return Ok(new UserProfileDto(user.Id, user.Username, user.Email, user.FullName, user.AvatarUrl, user.Role.ToString(), user.CreatedAt));
    }

    // ── Watchlists ────────────────────────────────────────────────────────

    /// <summary>Get the current user's watchlists.</summary>
    [HttpGet("me/watchlists")]
    public async Task<IActionResult> GetWatchlists(CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var lists = await uow.Repository<Watchlist>().FindAsync(w => w.UserId == GetCurrentUserId(), ct);
        return Ok(lists.Select(w => new WatchlistDto(w.Id, w.Name, w.Description, w.IsPublic, w.Items.Count, w.CreatedAt)));
    }

    /// <summary>Create a new watchlist.</summary>
    [HttpPost("me/watchlists")]
    public async Task<IActionResult> CreateWatchlist([FromBody] CreateWatchlistRequest request, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var watchlist = new Watchlist { UserId = GetCurrentUserId(), Name = request.Name, Description = request.Description, IsPublic = request.IsPublic };
        await uow.Repository<Watchlist>().AddAsync(watchlist, ct);
        await uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetWatchlists), new { id = watchlist.Id },
            new WatchlistDto(watchlist.Id, watchlist.Name, watchlist.Description, watchlist.IsPublic, 0, watchlist.CreatedAt));
    }

    /// <summary>Add an item to a watchlist.</summary>
    [HttpPost("me/watchlists/{id:int}/items")]
    public async Task<IActionResult> AddWatchlistItem(int id, [FromBody] AddWatchlistItemRequest request, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var watchlist = await uow.Repository<Watchlist>().GetByIdAsync(id, ct);
        if (watchlist is null || watchlist.UserId != GetCurrentUserId()) return NotFound();
        var item = new WatchlistItem { WatchlistId = id, MediaType = request.MediaType, MediaId = request.MediaId, Notes = request.Notes, AddedAt = DateTime.UtcNow };
        await uow.Repository<WatchlistItem>().AddAsync(item, ct);
        await uow.SaveChangesAsync(ct);
        return Ok(item);
    }

    /// <summary>Remove an item from a watchlist.</summary>
    [HttpDelete("me/watchlists/{id:int}/items/{mediaType}/{mediaId:int}")]
    public async Task<IActionResult> RemoveWatchlistItem(int id, MediaType mediaType, int mediaId, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var item = await uow.Repository<WatchlistItem>().FindOneAsync(wi => wi.WatchlistId == id && wi.MediaType == mediaType && wi.MediaId == mediaId, ct);
        if (item is null) return NotFound();
        uow.Repository<WatchlistItem>().Remove(item);
        await uow.SaveChangesAsync(ct);
        return NoContent();
    }

    // ── Favorites ─────────────────────────────────────────────────────────

    /// <summary>Get the current user's favorites.</summary>
    [HttpGet("me/favorites")]
    public async Task<IActionResult> GetFavorites(CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var favs = await uow.Repository<Favorite>().FindAsync(f => f.UserId == GetCurrentUserId(), ct);
        return Ok(favs.Select(f => new FavoriteDto(f.Id, f.MediaType, f.MediaId, f.CreatedAt)));
    }

    /// <summary>Add an item to favorites.</summary>
    [HttpPost("me/favorites")]
    public async Task<IActionResult> AddFavorite([FromBody] AddFavoriteRequest request, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var fav = new Favorite { UserId = GetCurrentUserId(), MediaType = request.MediaType, MediaId = request.MediaId, CreatedAt = DateTime.UtcNow };
        await uow.Repository<Favorite>().AddAsync(fav, ct);
        await uow.SaveChangesAsync(ct);
        return Ok(new FavoriteDto(fav.Id, fav.MediaType, fav.MediaId, fav.CreatedAt));
    }

    /// <summary>Remove a favorite.</summary>
    [HttpDelete("me/favorites/{id:int}")]
    public async Task<IActionResult> RemoveFavorite(int id, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var fav = await uow.Repository<Favorite>().FindOneAsync(f => f.Id == id && f.UserId == GetCurrentUserId(), ct);
        if (fav is null) return NotFound();
        uow.Repository<Favorite>().Remove(fav);
        await uow.SaveChangesAsync(ct);
        return NoContent();
    }

    // ── Watch History ─────────────────────────────────────────────────────

    /// <summary>Get the current user's watch history.</summary>
    [HttpGet("me/history")]
    public async Task<IActionResult> GetHistory([FromQuery] PaginationParams pagination, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var history = await uow.Repository<WatchHistory>().FindAsync(h => h.UserId == GetCurrentUserId(), ct);
        var ordered = history.OrderByDescending(h => h.WatchedAt).Skip((pagination.PageNumber - 1) * pagination.PageSize).Take(pagination.PageSize);
        return Ok(ordered.Select(h => new WatchHistoryDto(h.Id, h.MediaType, h.MediaId, h.EpisodeId, h.WatchedAt, h.Progress)));
    }

    /// <summary>Log a watched movie or episode.</summary>
    [HttpPost("me/history")]
    public async Task<IActionResult> LogWatched([FromBody] LogWatchedRequest request, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var entry = new WatchHistory { UserId = GetCurrentUserId(), MediaType = request.MediaType, MediaId = request.MediaId, EpisodeId = request.EpisodeId, Progress = request.Progress, WatchedAt = DateTime.UtcNow };
        await uow.Repository<WatchHistory>().AddAsync(entry, ct);
        await uow.SaveChangesAsync(ct);
        return Ok(new WatchHistoryDto(entry.Id, entry.MediaType, entry.MediaId, entry.EpisodeId, entry.WatchedAt, entry.Progress));
    }

    /// <summary>Get the current user's reviews.</summary>
    [HttpGet("me/reviews")]
    public async Task<IActionResult> GetMyReviews([FromQuery] PaginationParams pagination, CancellationToken ct)
    {
        var uow = HttpContext.RequestServices.GetRequiredService<MoviesAPI.Application.Interfaces.IUnitOfWork>();
        var mapper = HttpContext.RequestServices.GetRequiredService<IMapper>();
        var userId = GetCurrentUserId();
        var reviews = await uow.Repository<Review>().FindAsync(r => r.UserId == userId, ct);
        return Ok(reviews.OrderByDescending(r => r.CreatedAt));
    }
}
