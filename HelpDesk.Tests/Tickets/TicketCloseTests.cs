using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-30 / IHD-15: a ticket with status Resolved can be moved to Closed.
public class TicketCloseTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 10, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void ResolvedTicket_Close_ChangesStatusToClosed()
    {
        var ticket = CreateResolvedTicket();

        ticket.Close();

        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    private static Ticket CreateResolvedTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101", TicketStatus.Resolved);
}
