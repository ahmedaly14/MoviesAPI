using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

/// <summary>
/// Named UserRefreshToken (not RefreshToken) to avoid collision with the
/// Auth.Commands.RefreshToken namespace in the Application layer.
/// </summary>
public class UserRefreshToken : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? CreatedByIp { get; set; }
    public string? RevokedByIp { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive  => !IsRevoked && !IsExpired;
}
