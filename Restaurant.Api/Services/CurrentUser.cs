using System.Security.Claims;
using Restaurant.Application.Common;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Api.Services;

// Čita korisnika iz JWT tokena. Nalazi se u Api projektu jer zavisi od HTTP zahteva.
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string UserId => User?.FindFirstValue("sub")
        ?? throw new UnauthorizedException("Korisnik nije prijavljen.");

    public bool IsAdmin => User?.IsInRole(Roles.Admin) ?? false;
}
