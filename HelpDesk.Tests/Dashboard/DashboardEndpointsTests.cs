using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HelpDesk.Core.Users;
using HelpDesk.Tests.Persistence;
using HelpDesk.Tests.TestDoubles;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Dashboard;

// IHD-73 / SR-33, SR-34, SR-35: GET /dashboard. Each test uses its own empty database.
public class DashboardEndpointsTests
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var factory = new HelpDeskApiFactory();

        var response = await factory.CreateClient().GetAsync("/dashboard");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Requester_IsForbidden()
    {
        using var factory = new HelpDeskApiFactory();
        var requester = await factory.LoginAsync("Ayse", UserRole.Requester);

        var response = await requester.GetAsync("/dashboard");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(UserRole.Technician)]
    [InlineData(UserRole.ITManager)]
    public async Task ItStaffAndManager_CanSeeDashboard(UserRole role)
    {
        using var factory = new HelpDeskApiFactory();
        var client = await factory.LoginAsync("Selin", role);

        var dashboard = await client.GetFromJsonAsync<JsonElement>("/dashboard");

        Assert.Equal(0, dashboard.GetProperty("untaken").GetInt32());
        Assert.Equal(JsonValueKind.Null, dashboard.GetProperty("averageResolutionHours").ValueKind);
    }

    [Fact]
    public async Task ClosedTicket_IsIncludedInAverage()
    {
        using var factory = new HelpDeskApiFactory();
        var requester = await factory.LoginAsync("Ayse", UserRole.Requester);
        var staff = await factory.LoginAsync("Selin", UserRole.Technician);
        var closedId = await CreateTicket(requester);
        await CreateTicket(requester);

        (await staff.PostAsync($"/tickets/{closedId}/take", null)).EnsureSuccessStatusCode();
        (await staff.PatchAsJsonAsync($"/tickets/{closedId}/status", new { status = "Resolved" })).EnsureSuccessStatusCode();
        (await requester.PostAsJsonAsync($"/tickets/{closedId}/answer", new { answer = "Confirm" })).EnsureSuccessStatusCode();

        var dashboard = await staff.GetFromJsonAsync<JsonElement>("/dashboard");

        Assert.Equal(1, dashboard.GetProperty("untaken").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("openByStatus").GetProperty("New").GetInt32());
        Assert.Equal(JsonValueKind.Number, dashboard.GetProperty("averageResolutionHours").ValueKind);
    }

    [Fact]
    public async Task OverdueTicket_IsListedSeparately()
    {
        var clock = new ManualClock(DateTimeOffset.Parse("2026-12-21T10:00:00+03:00"));
        using var factory = new HelpDeskApiFactory();
        using var timed = factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(clock)));
        var requester = await timed.LoginAsync("Ayse", UserRole.Requester);
        var id = await CreateTicket(requester);
        clock.Advance(TimeSpan.FromHours(5));
        var manager = await timed.LoginAsync("Deniz", UserRole.ITManager);

        var dashboard = await manager.GetFromJsonAsync<JsonElement>("/dashboard");

        Assert.Equal(1, dashboard.GetProperty("overdueCount").GetInt32());
        Assert.Equal(id, dashboard.GetProperty("overdueTickets")[0].GetProperty("id").GetInt32());
    }

    private static async Task<int> CreateTicket(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/tickets", new { whatHappened = "Printer not working", where = "Room 101" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetInt32();
    }
}
