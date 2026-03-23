using MoviesAPI.Application.Mappings;

namespace MoviesAPI.Application.Features.Genres.DTOs;

public record GenreWithCountDto(int Id, string Name, string Slug, int MovieCount, int TvShowCount);
