using MoviesAPI.Application.Mappings;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.TvShows.DTOs;

public class TvShowSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? OriginalName { get; set; }
    public DateOnly? FirstAirDate { get; set; }
    public string? PosterUrl { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public double Popularity { get; set; }
    public TvShowStatus Status { get; set; }
    public IEnumerable<GenreDto> Genres { get; set; } = [];
}

public class TvShowDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? OriginalName { get; set; }
    public string? Overview { get; set; }
    public DateOnly? FirstAirDate { get; set; }
    public DateOnly? LastAirDate { get; set; }
    public TvShowStatus Status { get; set; }
    public TvShowType Type { get; set; }
    public int NumberOfSeasons { get; set; }
    public int NumberOfEpisodes { get; set; }
    public int? EpisodeRuntime { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public bool InProduction { get; set; }
    public LanguageDto? Language { get; set; }
    public IEnumerable<GenreDto> Genres { get; set; } = [];
    public IEnumerable<SeasonSummaryDto> Seasons { get; set; } = [];
    public IEnumerable<TvCastMemberDto> TopCast { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class SeasonSummaryDto
{
    public int Id { get; set; }
    public int SeasonNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly? AirDate { get; set; }
    public string? PosterUrl { get; set; }
    public int EpisodeCount { get; set; }
}

public class SeasonDetailDto
{
    public int Id { get; set; }
    public int TvShowId { get; set; }
    public int SeasonNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public string? PosterUrl { get; set; }
    public int EpisodeCount { get; set; }
    public IEnumerable<EpisodeDto> Episodes { get; set; } = [];
}

public class EpisodeDto
{
    public int Id { get; set; }
    public int EpisodeNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public DateOnly? AirDate { get; set; }
    public int? Runtime { get; set; }
    public string? StillUrl { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
}

public class TvCastMemberDto
{
    public int PersonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProfilePath { get; set; }
    public string Character { get; set; } = string.Empty;
    public int TotalEpisodeCount { get; set; }
}
