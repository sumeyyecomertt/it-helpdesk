using HelpDesk.Core.Dashboard;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Dashboard;

// IHD-73 / SR-35, SR-46: average time from creation to Closed, without On Hold time.
// All hours are counted (calendar time).
public class DashboardAverageTests
{
    private readonly ManualClock _clock = new(DateTimeOffset.Parse("2026-12-21T10:00:00+03:00"));

    [Fact]
    public void Average_UsesOnlyClosedTickets()
    {
        var first = TakenTicket();
        var second = TakenTicket();
        var stillOpen = TakenTicket();
        Wait(2);
        ResolveAndClose(first);
        Wait(2);
        ResolveAndClose(second);

        var summary = DashboardSummary.From([first, second, stillOpen]);

        Assert.Equal(TimeSpan.FromHours(3), summary.AverageResolutionTime);
    }

    [Fact]
    public void Average_DoesNotCountOnHoldTime()
    {
        var ticket = TakenTicket();
        Wait(1);
        ticket.PutOnHold(OnHoldReason.WaitingForPart, "selin", UserRole.Technician);
        Wait(3);
        ticket.ChangeStatus(TicketStatus.InProgress, "selin", UserRole.Technician);
        Wait(1);
        ResolveAndClose(ticket);

        var summary = DashboardSummary.From([ticket]);

        Assert.Equal(TimeSpan.FromHours(2), summary.AverageResolutionTime);
    }

    [Fact]
    public void Average_IncludesAutomaticallyClosedTickets()
    {
        var ticket = TakenTicket();
        ticket.ChangeStatus(TicketStatus.Resolved, "selin", UserRole.Technician);
        Wait(48);
        Assert.True(ticket.CloseAutomaticallyIfDue());

        var summary = DashboardSummary.From([ticket]);

        Assert.Equal(TimeSpan.FromHours(48), summary.AverageResolutionTime);
    }

    [Fact]
    public void Average_IsEmptyWhenNoTicketIsClosed()
    {
        var summary = DashboardSummary.From([TakenTicket()]);

        Assert.Null(summary.AverageResolutionTime);
    }

    private Ticket TakenTicket()
    {
        var ticket = new Ticket(_clock, "Printer not working", "Room 101");
        ticket.Take("selin", UserRole.Technician);
        return ticket;
    }

    private void Wait(int hours) => _clock.Advance(TimeSpan.FromHours(hours));

    private void ResolveAndClose(Ticket ticket)
    {
        ticket.ChangeStatus(TicketStatus.Resolved, "selin", UserRole.Technician);
        ticket.Close();
    }
}
