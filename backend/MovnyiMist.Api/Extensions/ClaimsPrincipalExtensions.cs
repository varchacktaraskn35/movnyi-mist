using System.Security.Claims;

namespace MovnyiMist.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Ідентифікатор користувача з JWT (claim NameIdentifier).</summary>
    public static string GetUserId(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Токен не містить ідентифікатора користувача.");
}
