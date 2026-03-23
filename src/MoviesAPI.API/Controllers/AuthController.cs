using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Features.Auth.Commands.Login;
using MoviesAPI.Application.Features.Auth.Commands.Logout;
using MoviesAPI.Application.Features.Auth.Commands.Register;
using MoviesAPI.Application.Features.Auth.Commands.RotateToken;

namespace MoviesAPI.API.Controllers;

/// <summary>Authentication and token management.</summary>
[Route("api/auth")]
[Tags("Auth")]
public class AuthController : BaseApiController
{
    /// <summary>Register a new user account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        var result = await Sender.Send(command, ct);
        if (!result.IsSuccess) return HandleResult(result);
        return CreatedAtAction(nameof(Register), result.Value);
    }

    /// <summary>Login and receive a JWT access token and refresh token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
        => HandleResult(await Sender.Send(command, ct));

    /// <summary>Refresh the access token using a valid refresh token.</summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken ct)
        => HandleResult(await Sender.Send(command, ct));

    /// <summary>Revoke the current refresh token (logout).</summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken ct)
        => HandleResult(await Sender.Send(command, ct));
}
