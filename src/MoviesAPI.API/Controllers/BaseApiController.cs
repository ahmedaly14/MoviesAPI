using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Application.Common;
using System.Security.Claims;

namespace MoviesAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _sender;
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result.Value);
        return result.StatusCode switch { 404 => NotFound(new { result.Error }), 403 => Forbid(), _ => BadRequest(new { result.Error }) };
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess) return NoContent();
        return result.StatusCode switch { 404 => NotFound(new { result.Error }), 403 => Forbid(), _ => BadRequest(new { result.Error }) };
    }

    protected int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim is null || !int.TryParse(claim.Value, out var id)) throw new UnauthorizedAccessException();
        return id;
    }

    protected string GetCurrentUserRole() => User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
}
