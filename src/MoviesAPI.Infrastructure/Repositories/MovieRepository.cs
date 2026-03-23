using Microsoft.EntityFrameworkCore;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Infrastructure.Data;

namespace MoviesAPI.Infrastructure.Repositories;

public class MovieRepository(AppDbContext context) : GenericRepository<Movie>(context), IMovieRepository
{
    public async Task<Movie?> GetMovieDetailAsync(int id, CancellationToken ct = default)
        => await Context.Movies.AsNoTracking()
            .Include(m => m.Language).Include(m => m.Genres)
            .Include(m => m.Cast).ThenInclude(c => c.Person)
            .Include(m => m.Crew).ThenInclude(c => c.Person)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<PagedResult<Movie>> GetPagedMoviesAsync(MovieFilter filter, CancellationToken ct = default)
    {
        var query = Context.Movies.AsNoTracking().Include(m => m.Language).Include(m => m.Genres).AsQueryable();

        if (filter.GenreId.HasValue) query = query.Where(m => m.Genres.Any(g => g.Id == filter.GenreId));
        if (filter.Year.HasValue) query = query.Where(m => m.ReleaseDate.HasValue && m.ReleaseDate.Value.Year == filter.Year.Value);
        if (filter.LanguageId.HasValue) query = query.Where(m => m.LanguageId == filter.LanguageId);
        if (filter.Status.HasValue) query = query.Where(m => m.Status == filter.Status.Value);

        query = (filter.SortBy?.ToLower(), filter.SortOrder?.ToLower()) switch
        {
            ("popularity",  "asc")  => query.OrderBy(m => m.Popularity),
            ("popularity",  _)      => query.OrderByDescending(m => m.Popularity),
            ("releasedate", "asc")  => query.OrderBy(m => m.ReleaseDate),
            ("releasedate", _)      => query.OrderByDescending(m => m.ReleaseDate),
            ("voteaverage", "asc")  => query.OrderBy(m => m.VoteAverage),
            ("voteaverage", _)      => query.OrderByDescending(m => m.VoteAverage),
            ("title",       "desc") => query.OrderByDescending(m => m.Title),
            _                       => query.OrderBy(m => m.Title),
        };

        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(ct);
        return PagedResult<Movie>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<IEnumerable<Movie>> GetTrendingAsync(int count, CancellationToken ct = default)
        => await Context.Movies.AsNoTracking().Include(m => m.Genres).OrderByDescending(m => m.Popularity).Take(count).ToListAsync(ct);

    public async Task<IEnumerable<Movie>> GetTopRatedAsync(int count, CancellationToken ct = default)
        => await Context.Movies.AsNoTracking().Include(m => m.Genres).Where(m => m.VoteCount >= 100).OrderByDescending(m => m.VoteAverage).Take(count).ToListAsync(ct);

    public async Task<IEnumerable<Movie>> GetUpcomingAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await Context.Movies.AsNoTracking().Include(m => m.Genres)
            .Where(m => m.ReleaseDate.HasValue && m.ReleaseDate.Value > today).OrderBy(m => m.ReleaseDate).Take(20).ToListAsync(ct);
    }

    public async Task<IEnumerable<Movie>> GetSimilarAsync(int movieId, int count, CancellationToken ct = default)
    {
        var genreIds = await Context.Movies.AsNoTracking().Where(m => m.Id == movieId).SelectMany(m => m.Genres.Select(g => g.Id)).ToListAsync(ct);
        return await Context.Movies.AsNoTracking().Include(m => m.Genres)
            .Where(m => m.Id != movieId && m.Genres.Any(g => genreIds.Contains(g.Id))).OrderByDescending(m => m.Popularity).Take(count).ToListAsync(ct);
    }

    public async Task<IEnumerable<Movie>> SearchAsync(string query, CancellationToken ct = default)
        => await Context.Movies.AsNoTracking().Include(m => m.Genres)
            .Where(m => EF.Functions.Like(m.Title, $"%{query}%") || EF.Functions.Like(m.OriginalTitle!, $"%{query}%"))
            .OrderByDescending(m => m.Popularity).Take(20).ToListAsync(ct);
}
