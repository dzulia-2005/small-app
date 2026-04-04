using System.Security.Claims;

namespace server.Extension;

public static class ClaimExtension
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.Claims.FirstOrDefault(s => s.Type == ClaimTypes.NameIdentifier).Value;
        return Guid.Parse(id);
    }
}