// ITMS.Api/Services/CurrentUserService.cs
using System.Security.Claims;
using ITMS.Application.Common;

namespace ITMS.Api.Services;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier);
    public string? UserName => User?.FindFirstValue(ClaimTypes.Name);
    public IReadOnlyCollection<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
}