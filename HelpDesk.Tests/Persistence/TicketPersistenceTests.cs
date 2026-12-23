using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Tests.Persistence;

// IHD-50 integration tests: the API with a real SQLite test database.
public class TicketPersistenceTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;

    public TicketPersistenceTests(HelpDeskApiFactory factory) => _factory = factory;

    [Fact]
    public async Task CreatedTicket_IsSavedAndReadBack()
    {
        var requester = await _factory.LoginAsync("Derya", UserRole.Requester);
        var created = await CreateTicket(requester, "Barcode scanner does not turn on", "Warehouse 2");

        var response = await requester.GetAsync($"/tickets/{created.Id}");
        var readBack = await response.Content.ReadFromJsonAsync<TicketResponse>(Json);
        var stored = _factory.ReadStoredTicket(created.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Barcode scanner does not turn on", readBack!.WhatHappened);
        Assert.Equal("Warehouse 2", readBack.Where);
        Assert.Equal(TicketStatus.New, readBack.Status);
        Assert.NotNull(stored);
        Assert.Equal("Barcode scanner does not turn on", stored!.WhatHappened);
        Assert.Equal("Warehouse 2", stored.Where);
        Assert.Equal(TicketStatus.New, stored.Status);
    }

    [Fact]
    public async Task StatusChange_IsPersisted()
    {
        var requester = await _factory.LoginAsync("Derya", UserRole.Requester);
        var selin = await _factory.LoginAsync("Selin", UserRole.Technician);
        var created = await CreateTicket(requester, "Printer not working", "Head office, room 101");

        var response = await selin.PatchAsJsonAsync(
            $"/tickets/{created.Id}/status",
            new { status = "InProgress" },
            Json);
        var stored = _factory.ReadStoredTicket(created.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(TicketStatus.InProgress, stored!.Status);
        Assert.Equal(TestUsers.EmailOf("Selin"), stored.AssignedTechnician);
    }

    [Fact]
    public async Task RejectedChange_LeavesStoredTicketUnchanged()
    {
        var requester = await _factory.LoginAsync("Derya", UserRole.Requester);
        var created = await CreateTicket(requester, "No network connection", "Warehouse 1");

        // A New ticket cannot be closed directly (only a Resolved ticket can be closed).
        var response = await requester.PatchAsJsonAsync(
            $"/tickets/{created.Id}/status",
            new { status = "Closed" },
            Json);
        var stored = _factory.ReadStoredTicket(created.Id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(TicketStatus.New, stored!.Status);
        Assert.Null(stored.AssignedTechnician);
    }

    private static async Task<TicketResponse> CreateTicket(HttpClient requester, string whatHappened, string where)
    {
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened, where }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }
}
