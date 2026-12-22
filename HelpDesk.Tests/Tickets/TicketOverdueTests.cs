using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-69 / SR-29, SR-30, SR-32: a New ticket that is not moved to In Progress within
// 30 working minutes (Urgent) or 4 working hours (Normal) is overdue.
// Working time: Monday – Friday, 08:30 – 17:30 (Türkiye time, UTC+3), lunch break not deducted,
// 2026–2027 public holidays not counted. All times below are Türkiye time (+03:00).
public class TicketOverdueTests
{
    // Limit exactly reached is not overdue; one minute after is overdue.
    // Created on Monday 21 December 2026 at 10:00.
    [Theory]
    [InlineData(TicketPriority.Normal, 240, false)]
    [InlineData(TicketPriority.Normal, 241, true)]
    [InlineData(TicketPriority.Urgent, 30, false)]
    [InlineData(TicketPriority.Urgent, 31, true)]
    public void NewTicket_AtAndAfterLimit(TicketPriority priority, int minutesLater, bool expectedOverdue)
    {
        var created = DateTimeOffset.Parse("2026-12-21T10:00:00+03:00");
        var clock = new ManualClock(created);
        var ticket = new Ticket(clock, "Printer not working", "Room 101", priority: priority);

        clock.Advance(TimeSpan.FromMinutes(minutesLater));

        Assert.Equal(expectedOverdue, ticket.IsOverdue());
    }

    // Normal ticket created on Friday 25 December 2026 at 15:00: 2.5 hours on Friday,
    // the weekend is not counted, the limit is reached on Monday at 10:00.
    [Theory]
    [InlineData("2026-12-26T12:00:00+03:00", false)]
    [InlineData("2026-12-28T10:00:00+03:00", false)]
    [InlineData("2026-12-28T10:01:00+03:00", true)]
    public void NormalTicketCreatedFridayAfternoon_LimitIsOnMonday(string now, bool expectedOverdue)
    {
        var ticket = CreateTicketAt("2026-12-25T15:00:00+03:00", TicketPriority.Normal, now);

        Assert.Equal(expectedOverdue, ticket.IsOverdue());
    }

    // Created outside working hours: counting starts at 08:30 on the next working day.
    [Theory]
    [InlineData("2026-12-21T07:00:00+03:00", TicketPriority.Urgent, "2026-12-21T09:00:00+03:00", false)]
    [InlineData("2026-12-21T07:00:00+03:00", TicketPriority.Urgent, "2026-12-21T09:01:00+03:00", true)]
    [InlineData("2026-12-22T19:00:00+03:00", TicketPriority.Normal, "2026-12-23T12:30:00+03:00", false)]
    [InlineData("2026-12-22T19:00:00+03:00", TicketPriority.Normal, "2026-12-23T12:31:00+03:00", true)]
    public void TicketCreatedOutsideWorkingHours_StartsCountingNextWorkingDay(
        string created, TicketPriority priority, string now, bool expectedOverdue)
    {
        var ticket = CreateTicketAt(created, priority, now);

        Assert.Equal(expectedOverdue, ticket.IsOverdue());
    }

    // Created the day before a public holiday: the holiday is not counted.
    // 15 July 2026 (Wednesday) and 1 January 2027 (Friday) are public holidays.
    [Theory]
    [InlineData("2026-07-14T15:00:00+03:00", "2026-07-16T10:00:00+03:00", false)]
    [InlineData("2026-07-14T15:00:00+03:00", "2026-07-16T10:01:00+03:00", true)]
    [InlineData("2026-12-31T15:00:00+03:00", "2027-01-04T10:00:00+03:00", false)]
    [InlineData("2026-12-31T15:00:00+03:00", "2027-01-04T10:01:00+03:00", true)]
    public void NormalTicketCreatedBeforePublicHoliday_HolidayIsNotCounted(string created, string now, bool expectedOverdue)
    {
        var ticket = CreateTicketAt(created, TicketPriority.Normal, now);

        Assert.Equal(expectedOverdue, ticket.IsOverdue());
    }

    // Only a New ticket can be overdue; a ticket taken in time stays not overdue later.
    [Fact]
    public void TicketTakenBeforeLimit_IsNotOverdueAfterLimit()
    {
        var created = DateTimeOffset.Parse("2026-12-21T10:00:00+03:00");
        var clock = new ManualClock(created);
        var ticket = new Ticket(clock, "Printer not working", "Room 101", priority: TicketPriority.Urgent);
        clock.Advance(TimeSpan.FromMinutes(10));
        ticket.Take("Selin", UserRole.Technician);

        clock.Advance(TimeSpan.FromHours(3));

        Assert.False(ticket.IsOverdue());
    }

    private static Ticket CreateTicketAt(string created, TicketPriority priority, string now)
    {
        var createdAt = DateTimeOffset.Parse(created);
        var clock = new ManualClock(createdAt);
        var ticket = new Ticket(clock, "Printer not working", "Room 101", priority: priority);
        clock.Advance(DateTimeOffset.Parse(now) - createdAt);
        return ticket;
    }
}