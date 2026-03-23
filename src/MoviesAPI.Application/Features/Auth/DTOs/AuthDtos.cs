namespace MoviesAPI.Application.Features.Auth.DTOs;

public record RegisterRequest(string Username, string Email, string Password, string? FullName);
public record LoginRequest(string Email, string Password);
public record RefreshTokenRequest(string RefreshToken);
public record LogoutRequest(string RefreshToken);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Token, string NewPassword);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record UserDto(int Id, string Username, string Email, string? FullName, string? AvatarUrl, string Role);
