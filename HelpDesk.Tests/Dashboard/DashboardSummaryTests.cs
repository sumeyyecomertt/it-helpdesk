using HelpDesk.Core.Dashboard;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Dashboard;

// IHD-73 / SR-33, SR-34: dashboard counts for a known set of tickets.
// "Open" means every status except Closed. "Untaken" means New with no holder.
public class DashboardSummaryTests
{
    // Monday 21 December 2026, 10:00 Turkiye time.
    private readonly ManualClock _clock = new(DateTimeOffset.Parse("2026-12-21T10:00:00+03:00"));

    [Fact]
    public void Overdue_CountsOnlyNewTicketsPastTheirLimit()
    {
        var late = NewTicket(TicketPriority.Urgent);
        var taken = NewTicket(TicketPriority.Urgent);
        taken.Take("selin", UserRole.Technician);
        _clock.Advance(TimeSpan.FromMinutes(31));
        var fresh = NewTicket(TicketPriority.Urgent);

        var summary = DashboardSummary.From([late, taken, fresh]);

        Assert.Equal(1, summary.Overdue);
    }

    [Fact]
    public void Untaken_CountsNewTicketsWithoutHolder_AndTheUrgentOnes()
    {
        var urgent = NewTicket(TicketPriority.Urgent);
        var normal = NewTicket(TicketPriority.Normal);
        var assigned = NewTicket(TicketPriority.Normal);
        assigned.Assign("selin");

        var summary = DashboardSummary.From([urgent, normal, assigned]);

        Assert.Equal(2, summary.Untaken);
        Assert.Equal(1, summary.UntakenUrgent);
    }

    [Fact]
    public void OpenTickets_AreCountedPerStaffStatusPriorityAndType_WithoutClosed()
    {
        var waiting = NewTicket(TicketPriority.Normal);
        var working = NewTicket(TicketPriority.Urgent);
        working.Take("selin", UserRole.Technician);
        working.SetType(TicketType.Printer, UserRole.Technician);
        var closed = NewTicket(TicketPriority.Normal);
        closed.Take("selin", UserRole.Technician);
        closed.SetType(TicketType.Network, UserRole.Technician);
        closed.ChangeStatus(TicketStatus.Resolved, "selin", UserRole.Technician);
        closed.Close();

        var summary = DashboardSummary.From([waiting, working, closed]);

        Assert.Equal(1, Assert.Single(summary.OpenPerStaff).Value);
        Assert.Equal(1, summary.OpenByStatus[TicketStatus.New]);
        Assert.Equal(1, summary.OpenByStatus[TicketStatus.InProgress]);
        Assert.False(summary.OpenByStatus.ContainsKey(TicketStatus.Closed));
        Assert.Equal(1, summary.OpenByPriority[TicketPriority.Normal]);
        Assert.Equal(1, summary.OpenByPriority[TicketPriority.Urgent]);
        Assert.Equal(1, Assert.Single(summary.OpenByType).Value);
        Assert.Equal(1, summary.OpenByType[TicketType.Printer]);
    }

    [Fact]
    public void Flagged_CountsTicketsFlaggedForTheItManager()
    {
        var escalated = NewTicket(TicketPriority.Urgent, "ayse");
        escalated.Take("selin", UserRole.Technician);
        escalated.ChangeStatus(TicketStatus.Resolved, "selin", UserRole.Technician);
        escalated.Answer(RequesterAnswer.NotSolved, "ayse", UserRole.Requester);
        escalated.ChangeStatus(TicketStatus.Resolved, "selin", UserRole.Technician);
        escalated.Answer(RequesterAnswer.NotSolved, "ayse", UserRole.Requester);
        var normal = NewTicket(TicketPriority.Normal);

        var summary = DashboardSummary.From([escalated, normal]);

        Assert.Equal(1, summary.FlaggedForItManager);
    }

    private Ticket NewTicket(TicketPriority priority, string? requester = null) =>
        new(_clock, "Printer not working", "Room 101", requester, priority);
}
