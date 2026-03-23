using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class Movie : SoftDeletableEntity
{
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Overview { get; set; }
    public string? Tagline { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public int? Runtime { get; set; }
    public decimal? Budget { get; set; }
    public decimal? Revenue { get; set; }
    public MovieStatus Status { get; set; } = MovieStatus.Released;
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string? ImdbId { get; set; }
    public int? TmdbId { get; set; }
    public bool IsAdult { get; set; }
    public double Popularity { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }

    public int? LanguageId { get; set; }
    public Language? Language { get; set; }

    public ICollection<Genre> Genres { get; set; } = [];
    public ICollection<MovieCast> Cast { get; set; } = [];
    public ICollection<MovieCrew> Crew { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
