using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.People.DTOs;

public class PersonDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public DateOnly? Birthday { get; set; }
    public DateOnly? Deathday { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? ProfilePath { get; set; }
    public KnownForDepartment KnownForDepartment { get; set; }
    public string? ImdbId { get; set; }
    public double Popularity { get; set; }
}

public class PersonSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProfilePath { get; set; }
    public KnownForDepartment KnownForDepartment { get; set; }
    public double Popularity { get; set; }
}
