using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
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

    // IHD-94 / SR-24, R33: only the requester of the ticket can close it by confirming the solution.
    [Fact]
    public void ResolvedTicket_ClosedByItsRequester_IsClosed()
    {
        var ticket = CreateResolvedTicketOf("Ayse");

        ticket.Close("Ayse", UserRole.Requester);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.False(ticket.ClosedAutomatically);
    }

    [Theory]
    [InlineData("Derya", UserRole.Requester)]
    [InlineData("Selin", UserRole.Technician)]
    [InlineData("Kemal", UserRole.ITManager)]
    public void ResolvedTicket_ClosedByAnotherUser_IsRejectedAndStaysResolved(string user, UserRole role)
    {
        var ticket = CreateResolvedTicketOf("Ayse");

        var error = Record.Exception(() => ticket.Close(user, role));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Only the requester of the ticket can close it", error.Message);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void NewTicket_ClosedByItsRequester_IsRejectedAndStaysNew()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");

        var error = Record.Exception(() => ticket.Close("Ayse", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Only a Resolved ticket can be closed", error.Message);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    private static Ticket CreateResolvedTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101", TicketStatus.Resolved);

    private static Ticket CreateResolvedTicketOf(string requester) =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101", TicketStatus.Resolved, requester);
}
