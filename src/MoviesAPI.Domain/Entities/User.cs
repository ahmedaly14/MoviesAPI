using MoviesAPI.Domain.Common;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsEmailVerified { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Watchlist> Watchlists { get; set; } = [];
    public ICollection<Favorite> Favorites { get; set; } = [];
    public ICollection<WatchHistory> WatchHistory { get; set; } = [];
    public ICollection<UserRefreshToken> RefreshTokens { get; set; } = [];
}
