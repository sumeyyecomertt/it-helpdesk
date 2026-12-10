using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-23 / SR-08: a newly created ticket has status New and a creation time.
public class TicketCreationTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 10, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void NewTicket_StartsWithStatusNew()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101");

        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    [Fact]
    public void NewTicket_StoresCreationTimeFromClock()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101");

        Assert.Equal(FixedNow, ticket.CreatedAt);
    }
}
