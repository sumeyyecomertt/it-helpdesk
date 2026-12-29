using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// SR-42: an overdue Urgent ticket is shown to the IT Manager and all IT staff; an overdue Normal
// ticket only to the IT Manager. The requester is never notified, and the priority is not changed.
// Overdue uses SR-29 / SR-30 (Urgent 30, Normal 240 working minutes). Times are Türkiye time (+03:00).
public class TicketOverdueNotificationTests
{
    // Monday 28 December 2026, 10:00: a business day, so working minutes equal clock minutes.
    private static readonly DateTimeOffset Created = DateTimeOffset.Parse("2026-12-28T10:00:00+03:00");

    [Theory]
    [InlineData(UserRole.ITManager, true)]
    [InlineData(UserRole.Technician, true)]
    [InlineData(UserRole.Requester, false)]
    public void OverdueUrgentTicket_NotifiesItManagerAndItStaff(UserRole role, bool expected)
    {
        var ticket = new Ticket(new FixedClock(Created), "Scanner line down", "Warehouse 1", "Ayse", TicketPriority.Urgent);

        Assert.Equal(expected, ticket.IsOverdueNotificationFor(role, Created.AddMinutes(31)));
    }

    [Theory]
    [InlineData(UserRole.ITManager, true)]
    [InlineData(UserRole.Technician, false)]
    [InlineData(UserRole.Requester, false)]
    public void OverdueNormalTicket_NotifiesOnlyItManager(UserRole role, bool expected)
    {
        var ticket = new Ticket(new FixedClock(Created), "Printer not working", "Room 101", "Ayse", TicketPriority.Normal);

        Assert.Equal(expected, ticket.IsOverdueNotificationFor(role, Created.AddMinutes(241)));
    }

    [Theory]
    [InlineData(UserRole.ITManager)]
    [InlineData(UserRole.Technician)]
    public void UrgentTicketAtTheLimit_NotifiesNobody(UserRole role)
    {
        var ticket = new Ticket(new FixedClock(Created), "Scanner line down", "Warehouse 1", "Ayse", TicketPriority.Urgent);

        Assert.False(ticket.IsOverdueNotificationFor(role, Created.AddMinutes(30)));
    }

    [Fact]
    public void TakenTicket_NotifiesNobody()
    {
        var clock = new ManualClock(Created);
        var ticket = new Ticket(clock, "Scanner line down", "Warehouse 1", "Ayse", TicketPriority.Urgent);
        clock.Advance(TimeSpan.FromMinutes(10));
        ticket.Take("Selin", UserRole.Technician);

        Assert.False(ticket.IsOverdueNotificationFor(UserRole.ITManager, Created.AddHours(3)));
    }

    [Fact]
    public void OverdueTicket_PriorityIsNotChanged()
    {
        var ticket = new Ticket(new FixedClock(Created), "Printer not working", "Room 101", "Ayse", TicketPriority.Normal);

        ticket.IsOverdueNotificationFor(UserRole.ITManager, Created.AddHours(5));

        Assert.Equal(TicketPriority.Normal, ticket.Priority);
    }
}
