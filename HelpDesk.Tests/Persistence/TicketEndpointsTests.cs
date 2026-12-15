using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Tests.Persistence;

// IHD-58 API acceptance tests: take, answer, list and reassign through the real API
// with a SQLite test database. Until login exists (Sprint 3), the user and role are sent
// with the request. Each test uses its own user names, because the tests in this class
// share one database.
public class TicketEndpointsTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;
    private readonly HttpClient _client;

    public TicketEndpointsTests(HelpDeskApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // SR-09, SR-10: a requester sees only their own tickets.
    [Fact]
    public async Task MyTickets_ContainOnlyTheRequestersOwnTickets()
    {
        var first = await CreateTicket("Printer not working", "Room 101", "Ayse");
        var second = await CreateTicket("No network connection", "Warehouse 1", "Ayse");
        await CreateTicket("Scanner does not turn on", "Warehouse 2", "Mehmet");

        var response = await _client.GetAsync("/tickets/mine?user=Ayse");
        var tickets = await response.Content.ReadFromJsonAsync<List<TicketResponse>>(Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { first.Id, second.Id }, tickets!.Select(t => t.Id));
        Assert.All(tickets!, t => Assert.Equal("Ayse", t.Requester));
    }

    // SR-23, SR-24: the requester confirms a Resolved ticket and it is Closed.
    [Fact]
    public async Task RequesterConfirmsResolvedTicket_TicketIsClosed()
    {
        var ticket = await CreateResolvedTicket("Deniz", "Selin");

        var response = await Answer(ticket.Id, "Confirm", "Deniz", "Requester");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Closed, stored!.Status);
    }

    // SR-23: only the ticket's own requester may answer; a rejected answer is not saved.
    [Fact]
    public async Task AnotherUserAnswers_IsRejectedAndTicketStaysResolved()
    {
        var ticket = await CreateResolvedTicket("Elif", "Okan");

        var response = await Answer(ticket.Id, "Confirm", "Can", "Requester");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // SR-15: IT staff see only the tickets they hold; the list is only for IT staff.
    [Fact]
    public async Task HeldTickets_ContainOnlyTicketsTheStaffMemberHolds()
    {
        var held = await CreateTicket("Monitor flickers", "Room 204", "Zeynep");
        await CreateTicket("Mouse broken", "Room 205", "Zeynep");
        await Take(held.Id, "Burak");

        var response = await _client.GetAsync("/tickets/held?user=Burak&role=Technician");
        var tickets = await response.Content.ReadFromJsonAsync<List<TicketResponse>>(Json);
        var byRequester = await _client.GetAsync("/tickets/held?user=Burak&role=Requester");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { held.Id }, tickets!.Select(t => t.Id));
        Assert.Equal(HttpStatusCode.BadRequest, byRequester.StatusCode);
    }

    // SR-16: only the IT Manager can reassign a ticket; a rejected reassignment is not saved.
    [Fact]
    public async Task Reassign_ByItManagerChangesHolder_ByItStaffIsRejected()
    {
        var ticket = await CreateTicket("Laptop does not start", "Head office", "Hakan");
        await Take(ticket.Id, "Tolga");

        var byStaff = await Reassign(ticket.Id, "Emre", "Technician");
        var afterRejected = _factory.ReadStoredTicket(ticket.Id);
        var byManager = await Reassign(ticket.Id, "Emre", "ITManager");
        var afterReassigned = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, byStaff.StatusCode);
        Assert.Equal("Tolga", afterRejected!.AssignedTechnician);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal("Emre", afterReassigned!.AssignedTechnician);
    }

    private async Task<TicketResponse> CreateTicket(string whatHappened, string where, string requester)
    {
        var response = await _client.PostAsJsonAsync("/tickets", new { whatHappened, where, requester }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }

    private async Task<TicketResponse> CreateResolvedTicket(string requester, string staffMember)
    {
        var ticket = await CreateTicket("Printer not working", "Room 101", requester);
        await Take(ticket.Id, staffMember);

        var resolved = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status", new { status = "Resolved" }, Json);
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);

        return ticket;
    }

    private async Task Take(int id, string staffMember)
    {
        var response = await _client.PostAsJsonAsync(
            $"/tickets/{id}/take", new { staffMember, role = "Technician" }, Json);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private Task<HttpResponseMessage> Answer(int id, string answer, string user, string role) =>
        _client.PostAsJsonAsync($"/tickets/{id}/answer", new { answer, user, role }, Json);

    private Task<HttpResponseMessage> Reassign(int id, string newHolder, string role) =>
        _client.PostAsJsonAsync($"/tickets/{id}/reassign", new { newHolder, role }, Json);
}
