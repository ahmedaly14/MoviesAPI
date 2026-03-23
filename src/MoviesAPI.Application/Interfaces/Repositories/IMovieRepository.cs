using MoviesAPI.Application.Common;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Interfaces.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<Movie?> GetMovieDetailAsync(int id, CancellationToken ct = default);
    Task<PagedResult<Movie>> GetPagedMoviesAsync(MovieFilter filter, CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetTrendingAsync(int count, CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetTopRatedAsync(int count, CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetUpcomingAsync(CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetSimilarAsync(int movieId, int count, CancellationToken ct = default);
    Task<IEnumerable<Movie>> SearchAsync(string query, CancellationToken ct = default);
}

public class MovieFilter : PaginationParams
{
    public int? GenreId { get; set; }
    public int? Year { get; set; }
    public int? LanguageId { get; set; }
    public MovieStatus? Status { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
}
