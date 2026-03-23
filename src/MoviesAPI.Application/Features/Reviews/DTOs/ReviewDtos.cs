using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.Reviews.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? UserAvatar { get; set; }
    public MediaType MediaType { get; set; }
    public int MediaId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int Rating { get; set; }
    public bool ContainsSpoilers { get; set; }
    public int LikeCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public record CreateReviewRequest(MediaType MediaType, int MediaId, string Title, string Body, int Rating, bool ContainsSpoilers);
public record UpdateReviewRequest(string Title, string Body, int Rating, bool ContainsSpoilers);
