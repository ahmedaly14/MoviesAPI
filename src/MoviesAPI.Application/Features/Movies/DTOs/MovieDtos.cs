using MoviesAPI.Application.Mappings;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.Movies.DTOs;

public class MovieSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? PosterUrl { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public double Popularity { get; set; }
    public MovieStatus Status { get; set; }
    public IEnumerable<GenreDto> Genres { get; set; } = [];
}

public class MovieDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Overview { get; set; }
    public string? Tagline { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public int? Runtime { get; set; }
    public decimal? Budget { get; set; }
    public decimal? Revenue { get; set; }
    public MovieStatus Status { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string? ImdbId { get; set; }
    public int? TmdbId { get; set; }
    public bool IsAdult { get; set; }
    public double Popularity { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public LanguageDto? Language { get; set; }
    public IEnumerable<GenreDto> Genres { get; set; } = [];
    public IEnumerable<CastMemberDto> TopCast { get; set; } = [];
    public IEnumerable<CrewMemberDto> KeyCrew { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CastMemberDto
{
    public CastMemberDto(int personId, string v1, string? v2, string character, int castOrder)
    {
        PersonId = personId;
        V1 = v1;
        V2 = v2;
        Character = character;
        CastOrder = castOrder;
    }

    public int PersonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProfilePath { get; set; }
    public string Character { get; set; } = string.Empty;
    public int Order { get; set; }
    public string V1 { get; }
    public string? V2 { get; }
    public int CastOrder { get; }
}

public class CrewMemberDto
{
    public CrewMemberDto(int personId, string v1, string? v2, string department, string job)
    {
        PersonId = personId;
        V1 = v1;
        V2 = v2;
        Department = department;
        Job = job;
    }

    public int PersonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProfilePath { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
    public string V1 { get; }
    public string? V2 { get; }
}
