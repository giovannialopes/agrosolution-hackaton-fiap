using System.Security.Claims;

namespace AgroSolutions.Property.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var sub = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                  ?? principal.FindFirst("sub")?.Value;

        return Guid.TryParse(sub, out var id) ? id : throw new UnauthorizedAccessException("User ID not found in token.");
    }
}
