using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class Review : SoftDeletableEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public MediaType MediaType { get; set; }
    public int MediaId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int Rating { get; set; }
    public bool ContainsSpoilers { get; set; }
    public int LikeCount { get; set; }

    public int? MovieId { get; set; }
    public Movie? Movie { get; set; }
    public int? TvShowId { get; set; }
    public TvShow? TvShow { get; set; }
}
