using HelpDesk.Api.Data;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Persistence;

// IHD-70 fix / SR-27, SR-32: the running API closes Resolved tickets automatically on a
// regular schedule and saves them. The schedule runs every 200 ms in these tests, and the
// application clock is a test clock, so "2 business days later" can be reached at once.
public class AutoCloseScheduleTests : IClassFixture<HelpDeskApiFactory>, IDisposable
{
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    // Resolved on Monday 21 December 2026 at 10:00 (Türkiye time): due on Wednesday 23 December at 10:00.
    private readonly ManualClock _clock = new(DateTimeOffset.Parse("2026-12-21T10:00:00+03:00"));
    private readonly WebApplicationFactory<Program> _app;

    public AutoCloseScheduleTests(HelpDeskApiFactory factory)
    {
        _app = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("AutoClose:Interval", "00:00:00.200");
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(_clock));
        });
    }

    [Fact]
    public async Task TicketResolvedTwoBusinessDaysAgo_IsClosedAndSavedBySchedule()
    {
        var id = SaveResolvedTicket();

        MoveClockTo("2026-12-23T10:00:00+03:00");

        Assert.Equal(TicketStatus.Closed, await WaitForStatus(id, TicketStatus.Closed));
    }

    [Fact]
    public async Task TicketResolvedOneBusinessDayAgo_StaysResolved()
    {
        var id = SaveResolvedTicket();

        MoveClockTo("2026-12-22T10:00:00+03:00");
        await Task.Delay(TimeSpan.FromSeconds(1)); // about five scheduled runs

        Assert.Equal(TicketStatus.Resolved, ReadStoredStatus(id));
    }

    public void Dispose() => _app.Dispose();

    private int SaveResolvedTicket()
    {
        using var scope = _app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        var ticket = new Ticket(_clock, "Printer not working", "Room 101", requester: "ayse@logistics.example");
        ticket.Take("Selin", UserRole.Technician);
        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);

        db.Tickets.Add(ticket);
        db.SaveChanges();
        return db.Entry(ticket).Property<int>("Id").CurrentValue;
    }

    private void MoveClockTo(string time) =>
        _clock.Advance(DateTimeOffset.Parse(time) - _clock.GetUtcNow());

    // Reads the status with a new DbContext, so the value comes from the database file.
    private TicketStatus ReadStoredStatus(int id)
    {
        using var scope = _app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        return db.Tickets
            .AsNoTracking()
            .Where(t => EF.Property<int>(t, "Id") == id)
            .Select(t => t.Status)
            .Single();
    }

    private async Task<TicketStatus> WaitForStatus(int id, TicketStatus expected)
    {
        var giveUpAt = DateTime.UtcNow + WaitLimit;
        var status = ReadStoredStatus(id);

        while (status != expected && DateTime.UtcNow < giveUpAt)
        {
            await Task.Delay(100);
            status = ReadStoredStatus(id);
        }

        return status;
    }
}