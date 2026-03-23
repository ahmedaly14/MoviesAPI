namespace MoviesAPI.Domain.Entities;

public class TvShowCast
{
    public int TvShowId { get; set; }
    public TvShow TvShow { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string Character { get; set; } = string.Empty;
    public int TotalEpisodeCount { get; set; }
}
