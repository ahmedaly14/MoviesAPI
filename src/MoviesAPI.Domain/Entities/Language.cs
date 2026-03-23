using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

public class Language : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string EnglishName { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = [];
    public ICollection<TvShow> TvShows { get; set; } = [];
}
