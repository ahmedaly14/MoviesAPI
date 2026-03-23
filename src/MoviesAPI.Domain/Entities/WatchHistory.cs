using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class WatchHistory : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public MediaType MediaType { get; set; }
    public int MediaId { get; set; }
    public int? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    public DateTime WatchedAt { get; set; }
    public int Progress { get; set; }
}
