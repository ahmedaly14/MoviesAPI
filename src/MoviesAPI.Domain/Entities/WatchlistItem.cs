using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class WatchlistItem
{
    public int WatchlistId { get; set; }
    public Watchlist Watchlist { get; set; } = null!;
    public MediaType MediaType { get; set; }
    public int MediaId { get; set; }
    public DateTime AddedAt { get; set; }
    public string? Notes { get; set; }
}
