using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HelpDesk.Core.Users;
using HelpDesk.Tests.Persistence;
using HelpDesk.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Reports;

// SR-42: GET /notifications/overdue. SR-47: GET /reports/management.
// Each test uses its own empty database and, where time matters, a test clock (SR-32).
// Times are Türkiye time (+03:00); Monday 21 December 2026 is a business day.
public class NotificationAndReportEndpointsTests
{
    private static readonly DateTimeOffset Monday10 = DateTimeOffset.Parse("2026-12-21T10:00:00+03:00");

    [Fact]
    public async Task OverdueNotifications_Requester_IsForbidden()
    {
        using var factory = new HelpDeskApiFactory();
        var requester = await factory.LoginAsync("Ayse", UserRole.Requester);

        var response = await requester.GetAsync("/notifications/overdue");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // A Normal ticket not taken within 4 working hours: the IT Manager is notified, IT staff are not.
    [Fact]
    public async Task OverdueNormalTicket_IsShownToItManagerOnly()
    {
        var clock = new ManualClock(Monday10);
        using var factory = new HelpDeskApiFactory();
        using var timed = WithClock(factory, clock);
        var requester = await timed.LoginAsync("Ayse", UserRole.Requester);
        var id = await CreateTicket(requester);
        clock.Advance(TimeSpan.FromHours(5));
        var manager = await timed.LoginAsync("Deniz", UserRole.ITManager);
        var staff = await timed.LoginAsync("Selin", UserRole.Technician);

        var forManager = await manager.GetFromJsonAsync<JsonElement>("/notifications/overdue");
        var forStaff = await staff.GetFromJsonAsync<JsonElement>("/notifications/overdue");

        var notification = Assert.Single(forManager.EnumerateArray());
        Assert.Equal(id, notification.GetProperty("id").GetInt32());
        Assert.Equal("Normal", notification.GetProperty("priority").GetString());
        Assert.Empty(forStaff.EnumerateArray());
    }

    [Fact]
    public async Task OverdueNotifications_TicketWithinLimit_IsNotShown()
    {
        var clock = new ManualClock(Monday10);
        using var factory = new HelpDeskApiFactory();
        using var timed = WithClock(factory, clock);
        var requester = await timed.LoginAsync("Ayse", UserRole.Requester);
        await CreateTicket(requester);
        clock.Advance(TimeSpan.FromHours(4));
        var manager = await timed.LoginAsync("Deniz", UserRole.ITManager);

        var forManager = await manager.GetFromJsonAsync<JsonElement>("/notifications/overdue");

        Assert.Empty(forManager.EnumerateArray());
    }

    [Theory]
    [InlineData(UserRole.Requester)]
    [InlineData(UserRole.Technician)]
    public async Task ManagementReport_NotItManager_IsForbidden(UserRole role)
    {
        using var factory = new HelpDeskApiFactory();
        var client = await factory.LoginAsync("Selin", role);

        var response = await client.GetAsync("/reports/management?from=2026-12-21&to=2026-12-27");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("/reports/management")]
    [InlineData("/reports/management?from=2026-12-21")]
    [InlineData("/reports/management?from=2026-12-27&to=2026-12-21")]
    public async Task ManagementReport_MissingOrReversedPeriod_IsBadRequest(string url)
    {
        using var factory = new HelpDeskApiFactory();
        var manager = await factory.LoginAsync("Deniz", UserRole.ITManager);

        var response = await manager.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Two tickets opened on Monday; one is taken after 10 minutes, resolved and confirmed.
    // The other is still New and not overdue, so its result is not known yet.
    [Fact]
    public async Task ManagementReport_CountsOpenedClosedAndTakenWithinTarget()
    {
        var clock = new ManualClock(Monday10);
        using var factory = new HelpDeskApiFactory();
        using var timed = WithClock(factory, clock);
        var requester = await timed.LoginAsync("Ayse", UserRole.Requester);
        var staff = await timed.LoginAsync("Selin", UserRole.Technician);
        var manager = await timed.LoginAsync("Deniz", UserRole.ITManager);
        var closedId = await CreateTicket(requester);
        await CreateTicket(requester);
        clock.Advance(TimeSpan.FromMinutes(10));
        (await staff.PostAsync($"/tickets/{closedId}/take", null)).EnsureSuccessStatusCode();
        (await staff.PatchAsJsonAsync($"/tickets/{closedId}/status", new { status = "Resolved" })).EnsureSuccessStatusCode();
        (await requester.PostAsJsonAsync($"/tickets/{closedId}/answer", new { answer = "Confirm" })).EnsureSuccessStatusCode();

        var report = await manager.GetFromJsonAsync<JsonElement>("/reports/management?from=2026-12-21&to=2026-12-21");
        var nextDay = await manager.GetFromJsonAsync<JsonElement>("/reports/management?from=2026-12-22&to=2026-12-22");

        Assert.Equal(2, report.GetProperty("opened").GetInt32());
        Assert.Equal(1, report.GetProperty("closed").GetInt32());
        Assert.Equal(1, report.GetProperty("closedConfirmedByRequester").GetInt32());
        Assert.Equal(0, report.GetProperty("closedAutomatically").GetInt32());
        Assert.Equal(1, report.GetProperty("takenWithinTarget").GetInt32());
        Assert.Equal(1, report.GetProperty("takenCounted").GetInt32());
        Assert.Equal(1.0, report.GetProperty("shareTakenWithinTarget").GetDouble());
        Assert.Equal(2, report.GetProperty("openedWithoutType").GetInt32());
        Assert.Equal(0, nextDay.GetProperty("opened").GetInt32());
        Assert.Equal(JsonValueKind.Null, nextDay.GetProperty("shareTakenWithinTarget").ValueKind);
    }

    private static WebApplicationFactory<Program> WithClock(HelpDeskApiFactory factory, TimeProvider clock) =>
        factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(clock)));

    private static async Task<int> CreateTicket(HttpClient requester)
    {
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened = "Printer not working", where = "Room 101" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }
}
