using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Api.Data;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Persistence;

// IHD-52 / SR-14: when two IT staff members take the same ticket at the same time,
// only the first succeeds; the check is a concurrency token in the data layer.
public class ConcurrentTakeTests : IClassFixture<HelpDeskApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HelpDeskApiFactory _factory;

    public ConcurrentTakeTests(HelpDeskApiFactory factory) => _factory = factory;

    [Fact]
    public async Task TwoStaffTakeSameTicketAtSameTime_OneSucceedsAndOneGetsConflict()
    {
        var created = await CreateTicket("Printer not working", "Head office, room 101");
        var selin = await _factory.LoginAsync("Selin", UserRole.Technician);
        var okan = await _factory.LoginAsync("Okan", UserRole.Technician);

        // Both requests read the ticket before either of them saves it.
        _factory.SaveGate.HoldUntil(2);
        var responses = await Task.WhenAll(
            selin.PostAsync($"/tickets/{created.Id}/take", null),
            okan.PostAsync($"/tickets/{created.Id}/take", null));
        _factory.SaveGate.Open();

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));

        var winner = await responses.Single(r => r.StatusCode == HttpStatusCode.OK)
            .Content.ReadFromJsonAsync<TicketResponse>(Json);
        var stored = _factory.ReadStoredTicket(created.Id);

        Assert.Equal(winner!.AssignedTechnician, stored!.AssignedTechnician);
        Assert.Equal(TicketStatus.InProgress, stored.Status);
    }

    [Fact]
    public async Task SecondSaveOfSameTicket_IsRejectedByConcurrencyToken()
    {
        var created = await CreateTicket("No network connection", "Warehouse 1");

        using var firstScope = _factory.Services.CreateScope();
        using var secondScope = _factory.Services.CreateScope();
        var firstDb = firstScope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        var secondDb = secondScope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        var firstCopy = firstDb.Tickets.Find(created.Id)!;
        var secondCopy = secondDb.Tickets.Find(created.Id)!;
        firstCopy.Take("Selin", UserRole.Technician);
        secondCopy.Take("Okan", UserRole.Technician);

        firstDb.SaveChanges();
        var error = Record.Exception(() => secondDb.SaveChanges());

        Assert.IsType<DbUpdateConcurrencyException>(error);
        Assert.Equal("Selin", _factory.ReadStoredTicket(created.Id)!.AssignedTechnician);
    }

    private async Task<TicketResponse> CreateTicket(string whatHappened, string where)
    {
        var requester = await _factory.LoginAsync("Gamze", UserRole.Requester);
        var response = await requester.PostAsJsonAsync("/tickets", new { whatHappened, where }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TicketResponse>(Json))!;
    }
}