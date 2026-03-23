using MoviesAPI.Application.Common;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Interfaces.Repositories;

public interface ITvShowRepository : IGenericRepository<TvShow>
{
    Task<TvShow?> GetTvShowDetailAsync(int id, CancellationToken ct = default);
    Task<PagedResult<TvShow>> GetPagedTvShowsAsync(TvShowFilter filter, CancellationToken ct = default);
    Task<IEnumerable<TvShow>> GetTrendingAsync(int count, CancellationToken ct = default);
    Task<IEnumerable<TvShow>> GetTopRatedAsync(int count, CancellationToken ct = default);
    Task<IEnumerable<TvShow>> GetAiringTodayAsync(CancellationToken ct = default);
    Task<IEnumerable<TvShow>> SearchAsync(string query, CancellationToken ct = default);
    Task<Season?> GetSeasonWithEpisodesAsync(int tvShowId, int seasonNumber, CancellationToken ct = default);
    Task<Episode?> GetEpisodeAsync(int tvShowId, int seasonNumber, int episodeNumber, CancellationToken ct = default);
}

public class TvShowFilter : PaginationParams
{
    public int? GenreId { get; set; }
    public int? Year { get; set; }
    public TvShowStatus? Status { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
}
