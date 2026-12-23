using HelpDesk.Core.Users;

namespace HelpDesk.Api.Auth;

// IHD-72: requests and responses of the login endpoints.
public sealed record RegisterRequest(string? Email, string? Password, string? DisplayName);

public sealed record LoginRequest(string? Email, string? Password);

public sealed record UserResponse(string Email, string DisplayName, UserRole Role)
{
    public static UserResponse From(UserAccount account) => new(account.Email, account.DisplayName, account.Role);

    public static UserResponse From(CurrentUser user) => new(user.Email, user.DisplayName, user.Role);
}
