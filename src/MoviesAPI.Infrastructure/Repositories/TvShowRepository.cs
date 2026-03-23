using Microsoft.EntityFrameworkCore;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Infrastructure.Data;

namespace MoviesAPI.Infrastructure.Repositories;

public class TvShowRepository(AppDbContext context) : GenericRepository<TvShow>(context), ITvShowRepository
{
    public async Task<TvShow?> GetTvShowDetailAsync(int id, CancellationToken ct = default)
        => await Context.TvShows.AsNoTracking()
            .Include(t => t.Language).Include(t => t.Genres)
            .Include(t => t.Seasons.OrderBy(s => s.SeasonNumber))
            .Include(t => t.Cast).ThenInclude(c => c.Person)
            .Include(t => t.Crew).ThenInclude(c => c.Person)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<PagedResult<TvShow>> GetPagedTvShowsAsync(TvShowFilter filter, CancellationToken ct = default)
    {
        var query = Context.TvShows.AsNoTracking().Include(t => t.Language).Include(t => t.Genres).AsQueryable();

        if (filter.GenreId.HasValue) query = query.Where(t => t.Genres.Any(g => g.Id == filter.GenreId));
        if (filter.Year.HasValue) query = query.Where(t => t.FirstAirDate.HasValue && t.FirstAirDate.Value.Year == filter.Year.Value);
        if (filter.Status.HasValue) query = query.Where(t => t.Status == filter.Status.Value);

        query = (filter.SortBy?.ToLower(), filter.SortOrder?.ToLower()) switch
        {
            ("popularity", "asc") => query.OrderBy(t => t.Popularity),
            ("popularity", _)     => query.OrderByDescending(t => t.Popularity),
            ("name",       "desc")=> query.OrderByDescending(t => t.Name),
            _                     => query.OrderBy(t => t.Name),
        };

        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(ct);
        return PagedResult<TvShow>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<IEnumerable<TvShow>> GetTrendingAsync(int count, CancellationToken ct = default)
        => await Context.TvShows.AsNoTracking().Include(t => t.Genres).OrderByDescending(t => t.Popularity).Take(count).ToListAsync(ct);

    public async Task<IEnumerable<TvShow>> GetTopRatedAsync(int count, CancellationToken ct = default)
        => await Context.TvShows.AsNoTracking().Include(t => t.Genres).Where(t => t.VoteCount >= 50).OrderByDescending(t => t.VoteAverage).Take(count).ToListAsync(ct);

    public async Task<IEnumerable<TvShow>> GetAiringTodayAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await Context.TvShows.AsNoTracking().Include(t => t.Genres)
            .Where(t => t.Status == Domain.Enums.TvShowStatus.Returning)
            .OrderByDescending(t => t.Popularity).Take(20).ToListAsync(ct);
    }

    public async Task<IEnumerable<TvShow>> SearchAsync(string query, CancellationToken ct = default)
        => await Context.TvShows.AsNoTracking().Include(t => t.Genres)
            .Where(t => EF.Functions.Like(t.Name, $"%{query}%") || EF.Functions.Like(t.OriginalName!, $"%{query}%"))
            .OrderByDescending(t => t.Popularity).Take(20).ToListAsync(ct);

    public async Task<Season?> GetSeasonWithEpisodesAsync(int tvShowId, int seasonNumber, CancellationToken ct = default)
        => await Context.Seasons.AsNoTracking()
            .Include(s => s.Episodes.OrderBy(e => e.EpisodeNumber))
            .FirstOrDefaultAsync(s => s.TvShowId == tvShowId && s.SeasonNumber == seasonNumber, ct);

    public async Task<Episode?> GetEpisodeAsync(int tvShowId, int seasonNumber, int episodeNumber, CancellationToken ct = default)
        => await Context.Episodes.AsNoTracking()
            .Include(e => e.Season)
            .FirstOrDefaultAsync(e => e.Season.TvShowId == tvShowId && e.Season.SeasonNumber == seasonNumber && e.EpisodeNumber == episodeNumber, ct);
}
