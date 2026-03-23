namespace MoviesAPI.Domain.Entities;

public class MovieCast
{
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string Character { get; set; } = string.Empty;
    public int CastOrder { get; set; }
}
