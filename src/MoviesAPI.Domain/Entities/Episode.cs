using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

public class Episode : BaseEntity
{
    public int SeasonId { get; set; }
    public Season Season { get; set; } = null!;
    public int EpisodeNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public int? Runtime { get; set; }
    public string? StillUrl { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
}
