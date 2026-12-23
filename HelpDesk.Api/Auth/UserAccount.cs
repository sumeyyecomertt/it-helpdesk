using HelpDesk.Core.Users;

namespace HelpDesk.Api.Auth;

// IHD-72 / SR-01, SR-03, NFR-03: a user who can log in. The password is never stored,
// only its salted hash (ASP.NET Core password hasher).
public sealed class UserAccount
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
}
