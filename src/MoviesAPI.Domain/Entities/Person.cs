using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class Person : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public DateOnly? Birthday { get; set; }
    public DateOnly? Deathday { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? ProfilePath { get; set; }
    public KnownForDepartment KnownForDepartment { get; set; } = KnownForDepartment.Acting;
    public string? ImdbId { get; set; }
    public int? TmdbId { get; set; }
    public double Popularity { get; set; }

    public ICollection<MovieCast> MovieRoles { get; set; } = [];
    public ICollection<MovieCrew> MovieCrewRoles { get; set; } = [];
    public ICollection<TvShowCast> TvShowRoles { get; set; } = [];
    public ICollection<TvShowCrew> TvShowCrewRoles { get; set; } = [];
}
