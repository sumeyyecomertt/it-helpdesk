using System.Security.Claims;
using HelpDesk.Core.Users;

namespace HelpDesk.Api.Auth;

// IHD-72: the logged-in user, read from the login cookie.
// The email is the user's identity on tickets (requester and holder); it is unique.
public sealed record CurrentUser(string Email, string DisplayName, UserRole Role)
{
    public static ClaimsPrincipal ToPrincipal(UserAccount account, string scheme) =>
        new(new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Name, account.DisplayName),
                new Claim(ClaimTypes.Role, account.Role.ToString())
            },
            scheme));

    public static CurrentUser From(ClaimsPrincipal principal) =>
        new(
            principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Enum.Parse<UserRole>(principal.FindFirstValue(ClaimTypes.Role) ?? nameof(UserRole.Requester)));
}
