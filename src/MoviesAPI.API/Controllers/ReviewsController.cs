using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Features.Reviews.Commands.CreateReview;
using MoviesAPI.Application.Features.Reviews.Commands.DeleteReview;
using MoviesAPI.Application.Features.Reviews.Commands.LikeReview;
using MoviesAPI.Application.Features.Reviews.Commands.UpdateReview;

namespace MoviesAPI.API.Controllers;

/// <summary>Review submission and management.</summary>
[Tags("Reviews")]
public class ReviewsController : BaseApiController
{
    /// <summary>Submit a review for a movie or TV show.</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewCommand command, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var cmd = command with { UserId = userId };
        var result = await Sender.Send(cmd, ct);
        if (!result.IsSuccess) return HandleResult(result);
        return CreatedAtAction(nameof(CreateReview), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Edit a review. [Owner or Admin/Moderator]</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateReview(int id, [FromBody] UpdateReviewCommand command, CancellationToken ct)
    {
        var cmd = command with { ReviewId = id, RequestingUserId = GetCurrentUserId(), RequestingUserRole = GetCurrentUserRole() };
        return HandleResult(await Sender.Send(cmd, ct));
    }

    /// <summary>Delete a review. [Owner or Admin/Moderator]</summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new DeleteReviewCommand(id, GetCurrentUserId(), GetCurrentUserRole()), ct));

    /// <summary>Like a review.</summary>
    [HttpPost("{id:int}/like")]
    [Authorize]
    public async Task<IActionResult> LikeReview(int id, CancellationToken ct)
        => HandleResult(await Sender.Send(new LikeReviewCommand(id, GetCurrentUserId()), ct));
}
