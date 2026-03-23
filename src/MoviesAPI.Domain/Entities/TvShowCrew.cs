namespace MoviesAPI.Domain.Entities;

public class TvShowCrew
{
    public int TvShowId { get; set; }
    public TvShow TvShow { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string Department { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
}
