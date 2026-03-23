namespace MoviesAPI.Application.Features.Users.DTOs;

public record UpdateProfileRequest(string? FullName, string? AvatarUrl);
public record UserProfileDto(int Id, string Username, string Email, string? FullName, string? AvatarUrl, string Role, DateTime CreatedAt);
public record CreateWatchlistRequest(string Name, string? Description, bool IsPublic);
public record AddWatchlistItemRequest(MoviesAPI.Domain.Enums.MediaType MediaType, int MediaId, string? Notes);
public record AddFavoriteRequest(MoviesAPI.Domain.Enums.MediaType MediaType, int MediaId);
public record LogWatchedRequest(MoviesAPI.Domain.Enums.MediaType MediaType, int MediaId, int? EpisodeId, int Progress);
public record WatchlistDto(int Id, string Name, string? Description, bool IsPublic, int ItemCount, DateTime CreatedAt);
public record FavoriteDto(int Id, MoviesAPI.Domain.Enums.MediaType MediaType, int MediaId, DateTime CreatedAt);
public record WatchHistoryDto(int Id, MoviesAPI.Domain.Enums.MediaType MediaType, int MediaId, int? EpisodeId, DateTime WatchedAt, int Progress);
