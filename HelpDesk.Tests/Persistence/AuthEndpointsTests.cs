using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Auth;
using HelpDesk.Core.Users;

namespace HelpDesk.Tests.Persistence;

// IHD-72 / SR-01 – SR-03: register, log in and log out through the real API with a SQLite test database.
public class AuthEndpointsTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;

    public AuthEndpointsTests(HelpDeskApiFactory factory) => _factory = factory;

    // SR-01, SR-03: each of the three roles can log in and the login carries the role.
    [Theory]
    [InlineData("Login Requester", UserRole.Requester)]
    [InlineData("Login Staff", UserRole.Technician)]
    [InlineData("Login Manager", UserRole.ITManager)]
    public async Task UserOfEachRole_CanLogIn_AndSeesOwnRole(string name, UserRole role)
    {
        var client = await _factory.LoginAsync(name, role);

        var me = await client.GetFromJsonAsync<UserResponse>("/auth/me", Json);

        Assert.Equal(TestUsers.EmailOf(name), me!.Email);
        Assert.Equal(name, me.DisplayName);
        Assert.Equal(role, me.Role);
    }

    // SR-01, SR-02: registration with a company email creates a requester who can log in.
    [Fact]
    public async Task RegisterWithCompanyEmail_CreatesRequester_ThatCanLogIn()
    {
        var client = _factory.CreateClient();
        var email = TestUsers.EmailOf("New Employee");

        var register = await client.PostAsJsonAsync("/auth/register",
            new { email, password = "Register-Pass-2026", displayName = "New Employee" }, Json);
        var registered = await register.Content.ReadFromJsonAsync<UserResponse>(Json);
        var login = await client.PostAsJsonAsync("/auth/login", new { email, password = "Register-Pass-2026" }, Json);

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Equal(UserRole.Requester, registered!.Role);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    // SR-02: registration with an email outside the company domain is rejected.
    [Fact]
    public async Task RegisterWithEmailOutsideCompanyDomain_IsRejected_AndCannotLogIn()
    {
        var client = _factory.CreateClient();

        var register = await client.PostAsJsonAsync("/auth/register",
            new { email = "someone@gmail.com", password = "Outside-Pass-2026", displayName = "Someone" }, Json);
        var login = await client.PostAsJsonAsync("/auth/login",
            new { email = "someone@gmail.com", password = "Outside-Pass-2026" }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, register.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    // SR-01: the same email cannot register twice.
    [Fact]
    public async Task RegisterTwiceWithSameEmail_SecondIsConflict()
    {
        var client = _factory.CreateClient();
        var email = TestUsers.EmailOf("Twice Employee");
        var body = new { email, password = "Twice-Pass-2026", displayName = "Twice Employee" };

        var first = await client.PostAsJsonAsync("/auth/register", body, Json);
        var second = await client.PostAsJsonAsync("/auth/register", body, Json);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    // SR-01: a wrong password does not log in.
    [Fact]
    public async Task LoginWithWrongPassword_IsUnauthorized()
    {
        _factory.EnsureUser("Wrong Password", UserRole.Requester);
        var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync("/auth/login",
            new { email = TestUsers.EmailOf("Wrong Password"), password = "Not-The-Password" }, Json);
        var me = await client.GetAsync("/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    // SR-01: after logout the user is no longer logged in.
    [Fact]
    public async Task Logout_EndsTheLogin()
    {
        var client = await _factory.LoginAsync("Logout User", UserRole.Requester);

        var logout = await client.PostAsync("/auth/logout", null);
        var me = await client.GetAsync("/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }
}
