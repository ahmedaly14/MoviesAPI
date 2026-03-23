using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class Favorite : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public MediaType MediaType { get; set; }
    public int MediaId { get; set; }
    public DateTime CreatedAt { get; set; }
}
