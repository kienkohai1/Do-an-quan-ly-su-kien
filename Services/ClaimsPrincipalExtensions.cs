using System.Security.Claims;

namespace quản_lý_sự_kiện.Services;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal? user)
    {
        var raw = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    public static string GetUserRole(this ClaimsPrincipal? user)
    {
        return user?.FindFirstValue(ClaimTypes.Role) ?? "Guest";
    }

    public static string GetDisplayName(this ClaimsPrincipal? user)
    {
        return user?.FindFirstValue(ClaimTypes.Name)
               ?? user?.FindFirstValue(ClaimTypes.Email)
               ?? "Khách";
    }
}
