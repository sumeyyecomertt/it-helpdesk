using HelpDesk.Core.Reports;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Reports;

// SR-47: for a chosen period the IT Manager sees tickets opened and closed, the share taken within
// the SR-29 target, and tickets by type; closed tickets are split into "confirmed by requester"
// and "closed automatically" (SR-27). Times are Türkiye time (+03:00).
public class ManagementReportTests
{
    // Period: Monday 21 December 2026 00:00 to Monday 28 December 2026 00:00.
    private static readonly DateTimeOffset PeriodStart = DateTimeOffset.Parse("2026-12-21T00:00:00+03:00");
    private static readonly DateTimeOffset PeriodEnd = DateTimeOffset.Parse("2026-12-28T00:00:00+03:00");

    [Fact]
    public void Opened_CountsOnlyTicketsCreatedInThePeriod()
    {
        var before = NewTicketAt("2026-12-20T12:00:00+03:00");
        var first = NewTicketAt("2026-12-21T00:00:00+03:00");
        var inside = NewTicketAt("2026-12-23T10:00:00+03:00");
        var atEnd = NewTicketAt("2026-12-28T00:00:00+03:00");

        var report = ManagementReport.From([before, first, inside, atEnd], PeriodStart, PeriodEnd, PeriodEnd);

        Assert.Equal(2, report.Opened);
    }

    [Fact]
    public void Closed_SplitsConfirmedByRequesterAndClosedAutomatically()
    {
        // Confirmed by the requester on Tuesday.
        var (confirmed, confirmedClock) = TakenTicketAt("2026-12-22T09:00:00+03:00");
        confirmed.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
        confirmedClock.Advance(TimeSpan.FromHours(1));
        confirmed.Answer(RequesterAnswer.Confirm, "Ayse", UserRole.Requester);

        // Resolved Monday 10:00, closed automatically 2 business days later (Wednesday 10:00).
        var (automatic, _) = TakenTicketAt("2026-12-21T10:00:00+03:00");
        automatic.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
        automatic.CloseAutomaticallyIfDue(DateTimeOffset.Parse("2026-12-23T10:00:00+03:00"));

        // Still Resolved: not counted as closed.
        var (open, _) = TakenTicketAt("2026-12-24T10:00:00+03:00");
        open.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);

        var report = ManagementReport.From([confirmed, automatic, open], PeriodStart, PeriodEnd, PeriodEnd);

        Assert.Equal(1, report.ClosedConfirmedByRequester);
        Assert.Equal(1, report.ClosedAutomatically);
        Assert.Equal(2, report.Closed);
        Assert.True(automatic.ClosedAutomatically);
        Assert.False(confirmed.ClosedAutomatically);
    }

    [Fact]
    public void TakenWithinTarget_UsesSr29LimitsAndLeavesOutTicketsWithUnknownResult()
    {
        // Normal, taken after 10 working minutes: within the 4-hour target.
        var quick = TicketTakenAfter("2026-12-22T09:00:00+03:00", TimeSpan.FromMinutes(10), TicketPriority.Normal);
        // Normal, taken after 5 working hours: not within the target.
        var late = TicketTakenAfter("2026-12-22T09:00:00+03:00", TimeSpan.FromHours(5), TicketPriority.Normal);
        // Urgent, taken after 31 working minutes: not within the 30-minute target.
        var lateUrgent = TicketTakenAfter("2026-12-22T09:00:00+03:00", TimeSpan.FromMinutes(31), TicketPriority.Urgent);
        // Still New and already overdue at the time of the report: counted, not within the target.
        var overdue = NewTicketAt("2026-12-23T09:00:00+03:00");
        // Still New and not overdue yet: left out.
        var waiting = NewTicketAt("2026-12-25T17:00:00+03:00");

        var now = DateTimeOffset.Parse("2026-12-25T17:20:00+03:00");
        var report = ManagementReport.From([quick, late, lateUrgent, overdue, waiting], PeriodStart, PeriodEnd, now);

        Assert.Equal(1, report.TakenWithinTarget);
        Assert.Equal(4, report.TakenCounted);
        Assert.Equal(0.25, report.ShareTakenWithinTarget);
    }

    [Fact]
    public void ShareTakenWithinTarget_IsNullWhenNoTicketHasAResult()
    {
        var report = ManagementReport.From([], PeriodStart, PeriodEnd, PeriodEnd);

        Assert.Null(report.ShareTakenWithinTarget);
        Assert.Equal(0, report.Opened);
    }

    [Fact]
    public void OpenedByType_CountsTypesAndTicketsWithoutType()
    {
        var printer1 = NewTicketAt("2026-12-22T10:00:00+03:00");
        printer1.SetType(TicketType.Printer, UserRole.Technician);
        var printer2 = NewTicketAt("2026-12-22T11:00:00+03:00");
        printer2.SetType(TicketType.Printer, UserRole.ITManager);
        var network = NewTicketAt("2026-12-22T12:00:00+03:00");
        network.SetType(TicketType.Network, UserRole.Technician);
        var noType = NewTicketAt("2026-12-22T13:00:00+03:00");

        var report = ManagementReport.From([printer1, printer2, network, noType], PeriodStart, PeriodEnd, PeriodEnd);

        Assert.Equal(2, report.OpenedByType[TicketType.Printer]);
        Assert.Equal(1, report.OpenedByType[TicketType.Network]);
        Assert.False(report.OpenedByType.ContainsKey(TicketType.Hardware));
        Assert.Equal(1, report.OpenedWithoutType);
    }

    [Fact]
    public void PeriodEndNotAfterStart_IsRejected()
    {
        var error = Record.Exception(() => ManagementReport.From([], PeriodEnd, PeriodStart, PeriodEnd));

        Assert.IsType<ArgumentException>(error);
    }

    private static Ticket NewTicketAt(string created, TicketPriority priority = TicketPriority.Normal) =>
        new(new FixedClock(DateTimeOffset.Parse(created)), "Printer not working", "Room 101", "Ayse", priority);

    private static (Ticket Ticket, ManualClock Clock) TakenTicketAt(string created)
    {
        var clock = new ManualClock(DateTimeOffset.Parse(created));
        var ticket = new Ticket(clock, "Printer not working", "Room 101", "Ayse");
        ticket.Take("Selin", UserRole.Technician);
        return (ticket, clock);
    }

    private static Ticket TicketTakenAfter(string created, TimeSpan after, TicketPriority priority)
    {
        var clock = new ManualClock(DateTimeOffset.Parse(created));
        var ticket = new Ticket(clock, "Printer not working", "Room 101", "Ayse", priority);
        clock.Advance(after);
        ticket.Take("Selin", UserRole.Technician);
        return ticket;
    }
}
