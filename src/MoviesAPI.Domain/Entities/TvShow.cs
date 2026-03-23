using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class TvShow : SoftDeletableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? OriginalName { get; set; }
    public string? Overview { get; set; }
    public DateOnly? FirstAirDate { get; set; }
    public DateOnly? LastAirDate { get; set; }
    public TvShowStatus Status { get; set; } = TvShowStatus.Returning;
    public TvShowType Type { get; set; } = TvShowType.Scripted;
    public int NumberOfSeasons { get; set; }
    public int NumberOfEpisodes { get; set; }
    public int? EpisodeRuntime { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public bool InProduction { get; set; }

    // Ratings & discovery (mirrors Movie fields)
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public double Popularity { get; set; }

    public int? LanguageId { get; set; }
    public Language? Language { get; set; }

    public ICollection<Genre> Genres { get; set; } = [];
    public ICollection<Season> Seasons { get; set; } = [];
    public ICollection<TvShowCast> Cast { get; set; } = [];
    public ICollection<TvShowCrew> Crew { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
