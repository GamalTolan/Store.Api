using Microsoft.AspNetCore.Http;
using Store.Application.Commons.Interfaces;
using System.Security.Claims;

namespace Store.Infrastructure.Identity;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public bool IsAuthenticated 
        => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    public Guid? Id
    {
        get
        {
            var userId = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return userId is not null ? Guid.Parse(userId) : Guid.Empty;
        }
    }

    public string Email
    {
        get
        {
            var email = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
            return email ?? string.Empty;
        }
    }

    public string? DisplayName
    {
        get
        {
            var displayName = httpContextAccessor.HttpContext?.User?.FindFirstValue("display_name");
            return displayName ?? null;
        }
    }
}
