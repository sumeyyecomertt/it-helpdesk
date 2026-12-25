using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HelpDesk.Core.Users;

namespace HelpDesk.Tests.Persistence;

// IHD-74: the web pages are served by the API, and IT staff get the list of open tickets they work from.
// Each test uses its own empty database.
public class WebPagesTests
{
    [Fact]
    public async Task StartPage_IsServed()
    {
        using var factory = new HelpDeskApiFactory();

        var response = await factory.CreateClient().GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<title>IT Help Desk</title>", html);
    }

    [Fact]
    public async Task OpenTickets_Anonymous_IsUnauthorized()
    {
        using var factory = new HelpDeskApiFactory();

        var response = await factory.CreateClient().GetAsync("/tickets/open");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OpenTickets_Requester_IsForbidden()
    {
        using var factory = new HelpDeskApiFactory();
        var requester = await factory.LoginAsync("Ayse", UserRole.Requester);

        var response = await requester.GetAsync("/tickets/open");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(UserRole.Technician)]
    [InlineData(UserRole.ITManager)]
    public async Task OpenTickets_ItStaff_SeeEveryTicketExceptClosed(UserRole role)
    {
        using var factory = new HelpDeskApiFactory();
        var requester = await factory.LoginAsync("Ayse", UserRole.Requester);
        var staff = await factory.LoginAsync("Selin", UserRole.Technician);
        var newId = await CreateTicket(requester);
        var closedId = await CreateTicket(requester);
        (await staff.PostAsync($"/tickets/{closedId}/take", null)).EnsureSuccessStatusCode();
        (await staff.PatchAsJsonAsync($"/tickets/{closedId}/status", new { status = "Resolved" })).EnsureSuccessStatusCode();
        (await requester.PostAsJsonAsync($"/tickets/{closedId}/answer", new { answer = "Confirm" })).EnsureSuccessStatusCode();
        var viewer = await factory.LoginAsync("Deniz", role);

        var tickets = await viewer.GetFromJsonAsync<JsonElement>("/tickets/open");

        var ids = tickets.EnumerateArray().Select(t => t.GetProperty("id").GetInt32()).ToList();
        Assert.Equal(new[] { newId }, ids);
    }

    private static async Task<int> CreateTicket(HttpClient requester)
    {
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened = "Printer is not working", where = "Floor 2" });
        response.EnsureSuccessStatusCode();
        var ticket = await response.Content.ReadFromJsonAsync<JsonElement>();
        return ticket.GetProperty("id").GetInt32();
    }
}
