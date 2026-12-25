using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Data;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Notifications;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Acceptance;

// IHD-75: the three scenarios in docs/requirements/scenarios.md as API-level acceptance tests.
// Each test runs against the real API and a SQLite test database (HelpDeskApiFactory), follows
// the scenario's initial conditions, normal flow and final state, and includes at least one exception.
// Each user logs in with the role the scenario gives them; each test uses its own user names,
// because the tests in this class share one database.
public class ScenarioAcceptanceTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;

    public ScenarioAcceptanceTests(HelpDeskApiFactory factory) => _factory = factory;

    // S1 – Create and resolve a ticket (with exception E1: required field missing).
    [Fact]
    public async Task S1_RequesterCreatesTicket_ItStaffResolvesIt_RequesterConfirms()
    {
        // Initial conditions: Ayşe is logged in as a requester, Selin as IT staff; Ayşe has no open ticket.
        var ayse = await Requester("Ayse S1");
        var selin = await Staff("Selin S1");
        Assert.Empty(await MyTickets(ayse));

        // E1 (step 1): "what happened" is empty, so no ticket is created and the error names the field (SR-06).
        var missingField = await ayse.PostAsJsonAsync("/tickets",
            new { whatHappened = "", where = "Warehouse 1, line 3" }, Json);
        Assert.Equal(HttpStatusCode.BadRequest, missingField.StatusCode);
        Assert.Contains("What happened", await missingField.Content.ReadAsStringAsync());
        Assert.Empty(await MyTickets(ayse));

        // Steps 1–2: Ayşe sends the form again; the ticket is saved as New with a number and creation time (SR-08).
        var created = await CreateTicket(ayse, "Barcode scanner does not start", "Warehouse 1, line 3");
        Assert.Equal(TicketStatus.New, created.Status);
        Assert.True(created.Id > 0);
        Assert.NotEqual(default, created.CreatedAt);

        // Steps 3–4: Selin takes the ticket; it is assigned to her and moves to In Progress (SR-13, SR-18).
        var taken = await Send(selin.PostAsync($"/tickets/{created.Id}/take", null));
        Assert.Equal(TicketStatus.InProgress, taken.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S1"), taken.AssignedTechnician);

        // Step 5: Ayşe sees in her list that the ticket is In Progress and that Selin handles it (SR-09).
        var seenByAyse = Assert.Single(await MyTickets(ayse));
        Assert.Equal(TicketStatus.InProgress, seenByAyse.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S1"), seenByAyse.AssignedTechnician);

        // Steps 6–7: Selin moves the ticket to Resolved; one simulated SMS is created for Ayşe (SR-21, SR-22).
        var resolved = await Send(ChangeStatus(selin, created.Id, "Resolved"));
        Assert.Equal(TicketStatus.Resolved, resolved.Status);
        var sms = Assert.Single(await SmsFor(ayse));
        Assert.Equal(TestUsers.EmailOf("Ayse S1"), sms.Recipient);

        // Steps 8–9: Ayşe answers Confirm and the ticket is Closed (SR-23, SR-24).
        var closed = await Send(Answer(ayse, created.Id, "Confirm"));
        Assert.Equal(TicketStatus.Closed, closed.Status);

        // Final state: Closed in the database, it can no longer be changed (SR-20), and Ayşe got one SMS.
        Assert.Equal(TicketStatus.Closed, ReadStored(created.Id).Status);
        var changeAfterClose = await ChangeStatus(selin, created.Id, "InProgress");
        Assert.Equal(HttpStatusCode.BadRequest, changeAfterClose.StatusCode);
        Assert.Equal(TicketStatus.Closed, ReadStored(created.Id).Status);
        Assert.Single(await SmsFor(ayse));
    }

    // S2 – Invalid status change (with exception E1: change by someone who does not hold the ticket).
    [Fact]
    public async Task S2_InvalidStatusChange_IsRejectedAndTicketIsUnchanged()
    {
        // Initial conditions: Mehmet's ticket is New and assigned to Selin; Okan is IT staff without this ticket.
        var mehmet = await Requester("Mehmet S2");
        var selin = await Staff("Selin S2");
        var okan = await Staff("Okan S2");
        var kemal = await Manager("Kemal S2");
        var created = await CreateTicket(mehmet, "Monitor stays black", "Head office, room 204");
        var assigned = await Send(kemal.PostAsJsonAsync($"/tickets/{created.Id}/reassign",
            new { newHolder = TestUsers.EmailOf("Selin S2") }, Json));
        Assert.Equal(TicketStatus.New, assigned.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S2"), assigned.AssignedTechnician);

        // Steps 1–4: Selin tries New -> Resolved; it is rejected with the current and allowed statuses (SR-18, SR-19).
        var skip = await ChangeStatus(selin, created.Id, "Resolved");
        Assert.Equal(HttpStatusCode.BadRequest, skip.StatusCode);
        Assert.Contains("Current status: New. Allowed next statuses: In Progress.", await skip.Content.ReadAsStringAsync());

        // Final state after the rejected attempt: still New, still assigned to Selin, nothing changed.
        var afterSkip = ReadStored(created.Id);
        Assert.Equal(TicketStatus.New, afterSkip.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S2"), afterSkip.Holder);

        // E1: Okan does not hold the ticket, so he cannot move it to In Progress (SR-21).
        var byOkan = await ChangeStatus(okan, created.Id, "InProgress");
        Assert.Equal(HttpStatusCode.BadRequest, byOkan.StatusCode);
        var afterOkan = ReadStored(created.Id);
        Assert.Equal(TicketStatus.New, afterOkan.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S2"), afterOkan.Holder);

        // Step 6: Selin starts work through the allowed transition; the ticket is In Progress.
        var started = await Send(ChangeStatus(selin, created.Id, "InProgress"));
        Assert.Equal(TicketStatus.InProgress, started.Status);
        Assert.Equal(TicketStatus.InProgress, ReadStored(created.Id).Status);
    }

    // S3 – Reopening a resolved ticket (with exception E3: answer to a closed ticket).
    [Fact]
    public async Task S3_RequesterReopensResolvedTicket_ItIsResolvedAgainAndClosed()
    {
        // Initial conditions: Zeynep's ticket is held by Selin, Resolved, reopen count 0, and Zeynep got the SMS.
        var zeynep = await Requester("Zeynep S3");
        var selin = await Staff("Selin S3");
        var created = await CreateTicket(zeynep, "Printer prints blank pages", "Head office, 2nd floor");
        await Send(selin.PostAsync($"/tickets/{created.Id}/take", null));
        await Send(ChangeStatus(selin, created.Id, "Resolved"));
        Assert.Equal(0, ReadStored(created.Id).ReopenCount);
        Assert.Single(await SmsFor(zeynep));

        // Steps 1–4: Zeynep answers Not solved; the ticket is In Progress again with the same holder, reopen count 1 (SR-25).
        var reopened = await Send(Answer(zeynep, created.Id, "NotSolved"));
        Assert.Equal(TicketStatus.InProgress, reopened.Status);
        Assert.Equal(TestUsers.EmailOf("Selin S3"), reopened.AssignedTechnician);
        Assert.Equal(1, ReadStored(created.Id).ReopenCount);

        // Step 5: Selin fixes it and moves the ticket to Resolved again.
        var resolvedAgain = await Send(ChangeStatus(selin, created.Id, "Resolved"));
        Assert.Equal(TicketStatus.Resolved, resolvedAgain.Status);

        // Step 6: Zeynep answers Confirm and the ticket is Closed (SR-24).
        var closed = await Send(Answer(zeynep, created.Id, "Confirm"));
        Assert.Equal(TicketStatus.Closed, closed.Status);

        // E3: Zeynep answers Not solved to the closed ticket; the answer is rejected (SR-28).
        var lateAnswer = await Answer(zeynep, created.Id, "NotSolved");
        Assert.Equal(HttpStatusCode.BadRequest, lateAnswer.StatusCode);

        // Final state: Closed, reopen count 1, Selin is still the holder.
        var final = ReadStored(created.Id);
        Assert.Equal(TicketStatus.Closed, final.Status);
        Assert.Equal(1, final.ReopenCount);
        Assert.Equal(TestUsers.EmailOf("Selin S3"), final.Holder);
    }

    private Task<HttpClient> Requester(string name) => _factory.LoginAsync(name, UserRole.Requester);

    private Task<HttpClient> Staff(string name) => _factory.LoginAsync(name, UserRole.Technician);

    private Task<HttpClient> Manager(string name) => _factory.LoginAsync(name, UserRole.ITManager);

    private static async Task<TicketResponse> CreateTicket(HttpClient requester, string whatHappened, string where)
    {
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened, where }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }

    // Sends a request that must succeed and returns the ticket from the response.
    private static async Task<TicketResponse> Send(Task<HttpResponseMessage> request)
    {
        var response = await request;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }

    private static Task<HttpResponseMessage> ChangeStatus(HttpClient user, int id, string status) =>
        user.PatchAsJsonAsync($"/tickets/{id}/status", new { status }, Json);

    private static Task<HttpResponseMessage> Answer(HttpClient user, int id, string answer) =>
        user.PostAsJsonAsync($"/tickets/{id}/answer", new { answer }, Json);

    private static async Task<List<TicketResponse>> MyTickets(HttpClient requester)
    {
        var response = await requester.GetAsync("/tickets/mine");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<TicketResponse>>(Json))!;
    }

    private static async Task<List<SmsMessage>> SmsFor(HttpClient requester)
    {
        var response = await requester.GetAsync("/notifications/sms");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<SmsMessage>>(Json))!;
    }

    // Reads the ticket with a new DbContext, so the values come from the test database, not from memory.
    private (TicketStatus Status, string? Holder, int ReopenCount) ReadStored(int id)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        var ticket = db.Tickets
            .AsNoTracking()
            .Single(t => EF.Property<int>(t, "Id") == id);
        return (ticket.Status, ticket.AssignedTechnician, ticket.ReopenCount);
    }
}