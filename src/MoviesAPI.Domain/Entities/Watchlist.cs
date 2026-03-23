using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

public class Watchlist : AuditableEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; }
    public ICollection<WatchlistItem> Items { get; set; } = [];
}
