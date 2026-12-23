using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace HelpDesk.Api.Auth;

// IHD-72 / SR-01 – SR-03: register, log in, log out and show the logged-in user.
// The login is kept in an HTTP-only cookie; passwords and emails are never written to the log.
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/auth").WithTags("Auth");

        auth.MapPost("/register", (RegisterRequest request, AccountService accounts) =>
        {
            try
            {
                var account = accounts.Register(request.Email, request.Password, request.DisplayName);
                return Results.Created("/auth/me", UserResponse.From(account));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        })
        .WithName("Register")
        .WithOpenApi();

        auth.MapPost("/login", async (LoginRequest request, AccountService accounts, HttpContext http, ILogger<AccountService> logger) =>
        {
            var account = accounts.FindByLogin(request.Email, request.Password);
            if (account is null)
            {
                logger.LogWarning("Login failed: wrong email or password.");
                return Results.Json(new { error = "The email or password is wrong." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
            await http.SignInAsync(scheme, CurrentUser.ToPrincipal(account, scheme));
            return Results.Ok(UserResponse.From(account));
        })
        .WithName("Login")
        .WithOpenApi();

        auth.MapPost("/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.NoContent();
        })
        .WithName("Logout")
        .WithOpenApi();

        auth.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(UserResponse.From(CurrentUser.From(user))))
            .RequireAuthorization()
            .WithName("Me")
            .WithOpenApi();
    }
}
