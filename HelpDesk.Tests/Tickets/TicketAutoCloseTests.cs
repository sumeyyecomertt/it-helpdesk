using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-70 / SR-27, SR-30, SR-32: if the requester answers "Not tested yet" or does not answer,
// a Resolved ticket is closed 2 business days after it was resolved, at the same time of day.
// "Not tested yet" does not restart the period. Weekends and public holidays are not business days.
// All times are Türkiye time (+03:00).
public class TicketAutoCloseTests
{
    // Resolved on Monday 21 December 2026 at 10:00: closes on Wednesday 23 December at 10:00.
    [Theory]
    [InlineData("2026-12-22T10:00:00+03:00", TicketStatus.Resolved)] // 1 business day after
    [InlineData("2026-12-23T09:59:00+03:00", TicketStatus.Resolved)] // one minute before the limit
    [InlineData("2026-12-23T10:00:00+03:00", TicketStatus.Closed)]   // exactly 2 business days
    public void ResolvedOnMonday_ClosesAfterExactlyTwoBusinessDays(string now, TicketStatus expected)
    {
        var (ticket, clock) = ResolvedTicketAt("2026-12-21T10:00:00+03:00");

        MoveClockTo(clock, now);
        ticket.CloseAutomaticallyIfDue();

        Assert.Equal(expected, ticket.Status);
    }

    // Resolved on Thursday 24 December 2026 at 10:00: Friday is 1 business day,
    // the weekend is not counted, so the ticket closes on Monday 28 December at 10:00.
    [Theory]
    [InlineData("2026-12-25T10:00:00+03:00", TicketStatus.Resolved)] // Friday: 1 business day
    [InlineData("2026-12-27T18:00:00+03:00", TicketStatus.Resolved)] // Sunday: still 1 business day
    [InlineData("2026-12-28T09:59:00+03:00", TicketStatus.Resolved)]
    [InlineData("2026-12-28T10:00:00+03:00", TicketStatus.Closed)]   // Monday: 2 business days
    public void ResolvedOnThursday_WeekendIsNotCounted(string now, TicketStatus expected)
    {
        var (ticket, clock) = ResolvedTicketAt("2026-12-24T10:00:00+03:00");

        MoveClockTo(clock, now);
        ticket.CloseAutomaticallyIfDue();

        Assert.Equal(expected, ticket.Status);
    }

    [Fact]
    public void NotTestedYetAnswer_DoesNotRestartThePeriod()
    {
        var (ticket, clock) = ResolvedTicketAt("2026-12-21T10:00:00+03:00");
        MoveClockTo(clock, "2026-12-22T15:00:00+03:00");
        ticket.Answer(RequesterAnswer.NotTestedYet, "Ayse", UserRole.Requester);

        MoveClockTo(clock, "2026-12-23T10:00:00+03:00");
        ticket.CloseAutomaticallyIfDue();

        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void TicketThatIsNotResolved_IsNotClosedAutomatically()
    {
        var clock = new ManualClock(DateTimeOffset.Parse("2026-12-21T10:00:00+03:00"));
        var ticket = new Ticket(clock, "Printer not working", "Room 101", requester: "Ayse");
        ticket.Take("Selin", UserRole.Technician);

        MoveClockTo(clock, "2026-12-28T10:00:00+03:00");
        ticket.CloseAutomaticallyIfDue();

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    private static (Ticket Ticket, ManualClock Clock) ResolvedTicketAt(string resolvedAt)
    {
        var clock = new ManualClock(DateTimeOffset.Parse(resolvedAt));
        var ticket = new Ticket(clock, "Printer not working", "Room 101", requester: "Ayse");
        ticket.Take("Selin", UserRole.Technician);
        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
        return (ticket, clock);
    }

    private static void MoveClockTo(ManualClock clock, string time) =>
        clock.Advance(DateTimeOffset.Parse(time) - clock.GetUtcNow());
}