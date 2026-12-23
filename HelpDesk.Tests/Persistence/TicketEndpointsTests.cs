using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Notifications;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Tests.Persistence;

// IHD-58 / IHD-91 / IHD-92 API acceptance tests: take, answer, list, reassign, and
// status transitions/permissions through the real API with a SQLite test database.
// Until login exists (Sprint 3), the user and role are sent with the request.
// Each test uses its own user names, because the tests in this class share one database.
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

    // IHD-91 / SR-18, SR-19: New -> Resolved is rejected with current status and allowed next statuses.
    [Fact]
    public async Task PatchStatus_NewToResolved_IsRejectedWithAllowedNextStatusesAndStaysNew()
    {
        var ticket = await CreateTicket("Keyboard stuck", "Room 301", "Pinar");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status", new { status = "Resolved" }, Json);
        var body = await response.Content.ReadAsStringAsync();
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Current status: New", body);
        Assert.Contains("Allowed next statuses: In Progress", body);
        Assert.Equal(TicketStatus.New, stored!.Status);
    }

    // IHD-91 / SR-18, SR-19: OnHold -> Resolved is rejected and ticket stays OnHold.
    [Fact]
    public async Task PatchStatus_OnHoldToResolved_IsRejectedAndStaysOnHold()
    {
        var ticket = await CreateTicket("Label printer jam", "Warehouse 3", "Kaan");
        await Take(ticket.Id, "Mert");

        var onHold = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "OnHold", technician = "Mert", role = "Technician" }, Json);
        Assert.Equal(HttpStatusCode.OK, onHold.StatusCode);

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Mert", role = "Technician" }, Json);
        var body = await response.Content.ReadAsStringAsync();
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Current status: On Hold", body);
        Assert.Contains("Allowed next statuses: In Progress", body);
        Assert.Equal(TicketStatus.OnHold, stored!.Status);
    }

    // IHD-91 / SR-21: PATCH /status to Resolved without role is rejected.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedWithoutRole_IsRejectedAndStaysInProgress()
    {
        var ticket = await CreateTicket("VPN drops", "Head office", "Seda");
        await Take(ticket.Id, "Arda");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Arda" }, Json);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-91 / SR-21: non-holder technician cannot resolve another technician's ticket via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByNonHolder_IsRejectedAndStaysInProgress()
    {
        var ticket = await CreateTicket("Wi-Fi slow", "Room 102", "Nehir");
        await Take(ticket.Id, "Kerem");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Yusuf", role = "Technician" }, Json);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-91 / SR-21: holding technician can move their InProgress ticket to Resolved via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByHoldingTechnician_MovesTicketToResolved()
    {
        var ticket = await CreateTicket("Headset muted", "Room 105", "Ceren");
        await Take(ticket.Id, "Baris");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Baris", role = "Technician" }, Json);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // IHD-92 / SR-21, R13: IT Manager can move an InProgress ticket to Resolved via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByItManager_MovesTicketToResolved()
    {
        var ticket = await CreateTicket("ERP login error", "Head office", "Bora");
        await Take(ticket.Id, "Onur");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Kemal", role = "ITManager" }, Json);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // IHD-92 / SR-21, R12: IT Manager cannot move an InProgress ticket to OnHold via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToOnHoldByItManager_IsRejectedAndStaysInProgress()
    {
        var ticket = await CreateTicket("Docking station dead", "Room 210", "Tuna");
        await Take(ticket.Id, "Furkan");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "OnHold", technician = "Kemal", role = "ITManager" }, Json);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-71 / SR-22: resolving a ticket through the API creates one simulated SMS for the requester.
    [Fact]
    public async Task PatchStatus_ToResolved_CreatesOneSimulatedSmsForRequester()
    {
        await CreateResolvedTicket("Esra", "Volkan");

        var messages = await SmsFor("Esra");

        var message = Assert.Single(messages);
        Assert.Equal("Esra", message.Recipient);
    }

    // IHD-71 / SR-22: a rejected move to Resolved creates no SMS.
    [Fact]
    public async Task PatchStatus_RejectedMoveToResolved_CreatesNoSimulatedSms()
    {
        var ticket = await CreateTicket("Monitor flickers", "Room 204", "Oya");

        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = "Volkan", role = "Technician" }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await SmsFor("Oya"));
    }

    private async Task<List<SmsMessage>> SmsFor(string recipient)
    {
        var response = await _client.GetAsync($"/notifications/sms?recipient={recipient}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<SmsMessage>>(Json))!;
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
            $"/tickets/{ticket.Id}/status",
            new { status = "Resolved", technician = staffMember, role = "Technician" }, Json);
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