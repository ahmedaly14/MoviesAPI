using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using MoviesAPI.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication;

namespace MoviesAPI.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;
    public int? UserId { get { var v = User?.FindFirstValue(ClaimTypes.NameIdentifier); return v is null ? null : int.Parse(v); } }
    public string? Username => User?.FindFirstValue(ClaimTypes.Name);
    public string? Role => User?.FindFirstValue(ClaimTypes.Role);
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
}
