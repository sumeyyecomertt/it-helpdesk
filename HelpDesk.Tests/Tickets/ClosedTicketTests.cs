using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-38 / SR-19, SR-20: a Closed ticket cannot change to In Progress.
public class ClosedTicketTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 10, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void ClosedTicket_ChangeToInProgress_IsRejectedAndStaysClosed()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", TicketStatus.Closed);

        var error = Record.Exception(() => ticket.ChangeStatus(TicketStatus.InProgress));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }
}