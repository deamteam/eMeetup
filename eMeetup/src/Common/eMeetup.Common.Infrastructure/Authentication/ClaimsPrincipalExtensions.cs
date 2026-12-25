using System.Diagnostics.Eventing.Reader;
using System.Security.Claims;
using eMeetup.Common.Application.Exceptions;

namespace eMeetup.Common.Infrastructure.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirst(CustomClaims.UserId)?.Value;

        return Guid.TryParse(userId, out Guid parsedUserId) ?
            parsedUserId :
            throw new EmeetupException("User identifier is unavailable");
    }

    public static Guid GetIdentityId(this ClaimsPrincipal? principal)
    {
        var value = principal?.FindFirst(CustomClaims.Sub)?.Value
                         ?? principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(value))
            throw new EmeetupException("User identity is unavailable");

        if (!Guid.TryParse(value, out var identityId))
            throw new EmeetupException("User identity is not a valid GUID");

        return identityId;
    }

    public static string GetUserName(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirst(CustomClaims.Username)?.Value ??
               throw new EmeetupException("User name is unavailable");
    }

    public static string? GetAvatarUrl(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirst(CustomClaims.AvatarUrl)?.Value;
    }
    
    public static HashSet<string> GetPermissions(this ClaimsPrincipal? principal)
    {
        IEnumerable<Claim> permissionClaims = principal?.FindAll(CustomClaims.Permission) ??
                                              throw new EmeetupException("Permissions are unavailable");

        return permissionClaims.Select(c => c.Value).ToHashSet();
    }
}
