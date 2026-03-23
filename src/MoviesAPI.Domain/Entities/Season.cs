using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

public class Season : BaseEntity
{
    public int TvShowId { get; set; }
    public TvShow TvShow { get; set; } = null!;
    public int SeasonNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public string? PosterUrl { get; set; }
    public int EpisodeCount { get; set; }
    public ICollection<Episode> Episodes { get; set; } = [];
}
