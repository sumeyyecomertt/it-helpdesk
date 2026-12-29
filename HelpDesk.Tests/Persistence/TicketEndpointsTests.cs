using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Notifications;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Tests.Persistence;

// IHD-58 / IHD-91 / IHD-92 API acceptance tests: take, answer, list, reassign, and
// status transitions/permissions through the real API with a SQLite test database.
// IHD-72: every request is made by a logged-in user; the user and role come from the login.
// Each test uses its own user names, because the tests in this class share one database.
public class TicketEndpointsTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;

    public TicketEndpointsTests(HelpDeskApiFactory factory) => _factory = factory;

    // SR-09, SR-10: a requester sees only their own tickets.
    [Fact]
    public async Task MyTickets_ContainOnlyTheRequestersOwnTickets()
    {
        var ayse = await Requester("Ayse");
        var mehmet = await Requester("Mehmet");
        var first = await CreateTicket(ayse, "Printer not working", "Room 101");
        var second = await CreateTicket(ayse, "No network connection", "Warehouse 1");
        await CreateTicket(mehmet, "Scanner does not turn on", "Warehouse 2");

        var response = await ayse.GetAsync("/tickets/mine");
        var tickets = await response.Content.ReadFromJsonAsync<List<TicketResponse>>(Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { first.Id, second.Id }, tickets!.Select(t => t.Id));
        Assert.All(tickets!, t => Assert.Equal(TestUsers.EmailOf("Ayse"), t.Requester));
    }

    // SR-10: a requester cannot open another requester's ticket.
    [Fact]
    public async Task GetTicket_ByAnotherRequester_IsNotFound()
    {
        var owner = await Requester("Leyla");
        var other = await Requester("Sinan");
        var ticket = await CreateTicket(owner, "Phone has no line", "Room 110");

        var byOwner = await owner.GetAsync($"/tickets/{ticket.Id}");
        var byOther = await other.GetAsync($"/tickets/{ticket.Id}");

        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byOther.StatusCode);
    }

    // SR-23, SR-24: the requester confirms a Resolved ticket and it is Closed.
    [Fact]
    public async Task RequesterConfirmsResolvedTicket_TicketIsClosed()
    {
        var deniz = await Requester("Deniz");
        var ticket = await CreateResolvedTicket(deniz, "Selin");

        var response = await Answer(deniz, ticket.Id, "Confirm");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Closed, stored!.Status);
    }

    // SR-23: only the ticket's own requester may answer; a rejected answer is not saved.
    [Fact]
    public async Task AnotherUserAnswers_IsRejectedAndTicketStaysResolved()
    {
        var elif = await Requester("Elif");
        var can = await Requester("Can");
        var ticket = await CreateResolvedTicket(elif, "Okan");

        var response = await Answer(can, ticket.Id, "Confirm");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // SR-15: IT staff see only the tickets they hold; the list is only for IT staff.
    [Fact]
    public async Task HeldTickets_ContainOnlyTicketsTheStaffMemberHolds()
    {
        var zeynep = await Requester("Zeynep");
        var burak = await Staff("Burak");
        var held = await CreateTicket(zeynep, "Monitor flickers", "Room 204");
        await CreateTicket(zeynep, "Mouse broken", "Room 205");
        await Take(burak, held.Id);

        var response = await burak.GetAsync("/tickets/held");
        var tickets = await response.Content.ReadFromJsonAsync<List<TicketResponse>>(Json);
        var byRequester = await zeynep.GetAsync("/tickets/held");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { held.Id }, tickets!.Select(t => t.Id));
        Assert.Equal(HttpStatusCode.Forbidden, byRequester.StatusCode);
    }

    // SR-16: only the IT Manager can reassign a ticket; a rejected reassignment is not saved.
    [Fact]
    public async Task Reassign_ByItManagerChangesHolder_ByItStaffIsRejected()
    {
        var hakan = await Requester("Hakan");
        var tolga = await Staff("Tolga");
        var manager = await Manager("Nihan");
        _factory.EnsureUser("Emre", UserRole.Technician);
        var ticket = await CreateTicket(hakan, "Laptop does not start", "Head office");
        await Take(tolga, ticket.Id);

        var byStaff = await Reassign(tolga, ticket.Id, TestUsers.EmailOf("Emre"));
        var afterRejected = _factory.ReadStoredTicket(ticket.Id);
        var byManager = await Reassign(manager, ticket.Id, TestUsers.EmailOf("Emre"));
        var afterReassigned = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, byStaff.StatusCode);
        Assert.Equal(TestUsers.EmailOf("Tolga"), afterRejected!.AssignedTechnician);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(TestUsers.EmailOf("Emre"), afterReassigned!.AssignedTechnician);
    }

    // IHD-91 / SR-18, SR-19: New -> Resolved is rejected with current status and allowed next statuses.
    [Fact]
    public async Task PatchStatus_NewToResolved_IsRejectedWithAllowedNextStatusesAndStaysNew()
    {
        var pinar = await Requester("Pinar");
        var staff = await Staff("Ilker");
        var ticket = await CreateTicket(pinar, "Keyboard stuck", "Room 301");

        var response = await ChangeStatus(staff, ticket.Id, "Resolved");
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
        var kaan = await Requester("Kaan");
        var mert = await Staff("Mert");
        var ticket = await CreateTicket(kaan, "Label printer jam", "Warehouse 3");
        await Take(mert, ticket.Id);

        var onHold = await PutOnHold(mert, ticket.Id, "WaitingForPart");
        Assert.Equal(HttpStatusCode.OK, onHold.StatusCode);

        var response = await ChangeStatus(mert, ticket.Id, "Resolved");
        var body = await response.Content.ReadAsStringAsync();
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Current status: On Hold", body);
        Assert.Contains("Allowed next statuses: In Progress", body);
        Assert.Equal(TicketStatus.OnHold, stored!.Status);
    }

    // IHD-72 / SR-21: a requester's own login cannot resolve a ticket; it stays In Progress.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByRequester_IsRejectedAndStaysInProgress()
    {
        var seda = await Requester("Seda");
        var arda = await Staff("Arda");
        var ticket = await CreateTicket(seda, "VPN drops", "Head office");
        await Take(arda, ticket.Id);

        var response = await ChangeStatus(seda, ticket.Id, "Resolved");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-91 / SR-21: non-holder technician cannot resolve another technician's ticket via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByNonHolder_IsRejectedAndStaysInProgress()
    {
        var nehir = await Requester("Nehir");
        var kerem = await Staff("Kerem");
        var yusuf = await Staff("Yusuf");
        var ticket = await CreateTicket(nehir, "Wi-Fi slow", "Room 102");
        await Take(kerem, ticket.Id);

        var response = await ChangeStatus(yusuf, ticket.Id, "Resolved");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-91 / SR-21: holding technician can move their InProgress ticket to Resolved via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByHoldingTechnician_MovesTicketToResolved()
    {
        var ceren = await Requester("Ceren");
        var baris = await Staff("Baris");
        var ticket = await CreateTicket(ceren, "Headset muted", "Room 105");
        await Take(baris, ticket.Id);

        var response = await ChangeStatus(baris, ticket.Id, "Resolved");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // IHD-92 / SR-21, R13: IT Manager can move an InProgress ticket to Resolved via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToResolvedByItManager_MovesTicketToResolved()
    {
        var bora = await Requester("Bora");
        var onur = await Staff("Onur");
        var manager = await Manager("Nihan");
        var ticket = await CreateTicket(bora, "ERP login error", "Head office");
        await Take(onur, ticket.Id);

        var response = await ChangeStatus(manager, ticket.Id, "Resolved");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // IHD-92 / SR-21, R12: IT Manager cannot move an InProgress ticket to OnHold via PATCH /status.
    [Fact]
    public async Task PatchStatus_InProgressToOnHoldByItManager_IsRejectedAndStaysInProgress()
    {
        var tuna = await Requester("Tuna");
        var furkan = await Staff("Furkan");
        var manager = await Manager("Nihan");
        var ticket = await CreateTicket(tuna, "Docking station dead", "Room 210");
        await Take(furkan, ticket.Id);

        var response = await ChangeStatus(manager, ticket.Id, "OnHold");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // IHD-71 / SR-22: resolving a ticket through the API creates one simulated SMS for the requester.
    [Fact]
    public async Task PatchStatus_ToResolved_CreatesOneSimulatedSmsForRequester()
    {
        var esra = await Requester("Esra");
        await CreateResolvedTicket(esra, "Volkan");

        var messages = await SmsFor(esra);

        var message = Assert.Single(messages);
        Assert.Equal(TestUsers.EmailOf("Esra"), message.Recipient);
    }

    // IHD-71 / SR-22: a rejected move to Resolved creates no SMS.
    [Fact]
    public async Task PatchStatus_RejectedMoveToResolved_CreatesNoSimulatedSms()
    {
        var oya = await Requester("Oya");
        var volkan = await Staff("Volkan");
        var ticket = await CreateTicket(oya, "Monitor flickers", "Room 204");

        var response = await ChangeStatus(volkan, ticket.Id, "Resolved");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await SmsFor(oya));
    }

    // IHD-72 / SR-01: ticket endpoints need a logged-in user.
    [Fact]
    public async Task TicketEndpoints_WithoutLogin_ReturnUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var create = await anonymous.PostAsJsonAsync("/tickets", new { whatHappened = "x", where = "y" }, Json);
        var mine = await anonymous.GetAsync("/tickets/mine");

        Assert.Equal(HttpStatusCode.Unauthorized, create.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, mine.StatusCode);
    }

    // SR-36: On Hold without a reason is rejected and the ticket stays In Progress.
    [Fact]
    public async Task PatchStatus_OnHoldWithoutReason_IsRejectedAndStaysInProgress()
    {
        var gamze = await Requester("Gamze");
        var emre = await Staff("Emre");
        var ticket = await CreateTicket(gamze, "Scanner cable broken", "Warehouse 2");
        await Take(emre, ticket.Id);

        var response = await ChangeStatus(emre, ticket.Id, "OnHold");
        var body = await response.Content.ReadAsStringAsync();
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("A reason is required", body);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
    }

    // SR-36: the holder puts the ticket On Hold with a reason; the requester sees the reason.
    [Fact]
    public async Task PatchStatus_OnHoldWithReason_RequesterSeesTheReason()
    {
        var irmak = await Requester("Irmak");
        var sarp = await Staff("Sarp");
        var ticket = await CreateTicket(irmak, "Laptop screen cracked", "Head office, desk 14");
        await Take(sarp, ticket.Id);

        var response = await PutOnHold(sarp, ticket.Id, "WaitingForPart");
        var seen = await irmak.GetFromJsonAsync<TicketResponse>($"/tickets/{ticket.Id}", Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.OnHold, seen!.Status);
        Assert.Equal(OnHoldReason.WaitingForPart, seen.OnHoldReason);
    }

    // IHD-94 / SR-24, R33: another user cannot close a Resolved ticket; it stays Resolved.
    [Theory]
    [InlineData(UserRole.Requester)]
    [InlineData(UserRole.Technician)]
    [InlineData(UserRole.ITManager)]
    public async Task PatchStatus_ResolvedToClosedByAnotherUser_IsRejectedAndStaysResolved(UserRole role)
    {
        var lale = await Requester("Lale");
        var ticket = await CreateResolvedTicket(lale, "Utku");
        var other = await _factory.LoginAsync($"Other {role}", role);

        var response = await ChangeStatus(other, ticket.Id, "Closed");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.Resolved, stored!.Status);
    }

    // IHD-94 / SR-24: the requester of the ticket can close it.
    [Fact]
    public async Task PatchStatus_ResolvedToClosedByItsRequester_IsClosed()
    {
        var melis = await Requester("Melis");
        var ticket = await CreateResolvedTicket(melis, "Utku");

        var response = await ChangeStatus(melis, ticket.Id, "Closed");
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.Closed, stored!.Status);
    }

    // IHD-93 / SR-13, SR-20: a Closed ticket that has no holder (escalated, then resolved by the
    // IT Manager and confirmed) cannot be taken; it stays Closed.
    [Fact]
    public async Task Take_ClosedTicketWithoutHolder_IsRejectedAndStaysClosed()
    {
        var ozge = await Requester("Ozge");
        var cem = await Staff("Cem");
        var manager = await Manager("Sevgi");
        var other = await Staff("Doruk");
        var ticket = await CreateTicket(ozge, "Phone has no dial tone", "Warehouse 1, office");
        await Take(cem, ticket.Id);
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await ChangeStatus(cem, ticket.Id, "Resolved")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await Answer(ozge, ticket.Id, "NotSolved")).StatusCode);
        }
        Assert.Equal(HttpStatusCode.OK, (await ChangeStatus(manager, ticket.Id, "Resolved")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Answer(ozge, ticket.Id, "Confirm")).StatusCode);

        var response = await other.PostAsync($"/tickets/{ticket.Id}/take", null);
        var stored = _factory.ReadStoredTicket(ticket.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.Closed, stored!.Status);
        Assert.Null(stored.AssignedTechnician);
    }

    private static Task<HttpResponseMessage> PutOnHold(HttpClient user, int id, string reason) =>
        user.PatchAsJsonAsync($"/tickets/{id}/status", new { status = "OnHold", reason }, Json);

    private Task<HttpClient> Requester(string name) => _factory.LoginAsync(name, UserRole.Requester);

    private Task<HttpClient> Staff(string name) => _factory.LoginAsync(name, UserRole.Technician);

    private Task<HttpClient> Manager(string name) => _factory.LoginAsync(name, UserRole.ITManager);

    private static async Task<List<SmsMessage>> SmsFor(HttpClient requester)
    {
        var response = await requester.GetAsync("/notifications/sms");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<SmsMessage>>(Json))!;
    }

    private static async Task<TicketResponse> CreateTicket(HttpClient requester, string whatHappened, string where)
    {
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened, where }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }

    private async Task<TicketResponse> CreateResolvedTicket(HttpClient requester, string staffName)
    {
        var staff = await Staff(staffName);
        var ticket = await CreateTicket(requester, "Printer not working", "Room 101");
        await Take(staff, ticket.Id);

        var resolved = await ChangeStatus(staff, ticket.Id, "Resolved");
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);

        return ticket;
    }

    private static async Task Take(HttpClient staff, int id)
    {
        var response = await staff.PostAsync($"/tickets/{id}/take", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static Task<HttpResponseMessage> ChangeStatus(HttpClient user, int id, string status) =>
        user.PatchAsJsonAsync($"/tickets/{id}/status", new { status }, Json);

    private static Task<HttpResponseMessage> Answer(HttpClient user, int id, string answer) =>
        user.PostAsJsonAsync($"/tickets/{id}/answer", new { answer }, Json);

    private static Task<HttpResponseMessage> Reassign(HttpClient manager, int id, string newHolder) =>
        manager.PostAsJsonAsync($"/tickets/{id}/reassign", new { newHolder }, Json);
}
