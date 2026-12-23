using System.Net;
using System.Net.Http.Json;
using HelpDesk.Api.Auth;
using HelpDesk.Api.Data;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Persistence;

// IHD-72: creates a synthetic user in the test database and returns an HttpClient that is logged in as that user.
// Each client keeps its own login cookie, so a test can act as several users.
public static class TestUsers
{
    public const string Domain = "logistics.example";
    public const string Password = "Test-Pass-2026";

    public static string EmailOf(string name) => $"{name.ToLowerInvariant().Replace(' ', '.')}@{Domain}";

    public static void EnsureUser(this WebApplicationFactory<Program> factory, string name, UserRole role)
    {
        var email = EmailOf(name);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        if (!db.Users.Any(u => u.Email == email))
        {
            scope.ServiceProvider.GetRequiredService<AccountService>().Create(email, Password, name, role);
        }
    }

    public static async Task<HttpClient> LoginAsync(this WebApplicationFactory<Program> factory, string name, UserRole role)
    {
        factory.EnsureUser(name, role);

        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/auth/login", new { email = EmailOf(name), password = Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return client;
    }
}
