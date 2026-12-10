using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-29 / SR-18, SR-21, IHD-15, IHD-28: an assigned ticket can be moved to In Progress
// only by the technician it is assigned to.
public class TicketStartWorkTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 10, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void AssignedTicket_StartWorkByAssignedTechnician_MovesToInProgress()
    {
        var ticket = CreateTicketAssignedTo("Selin");

        ticket.StartWork("Selin");

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal("Selin", ticket.AssignedTechnician);
    }

    [Fact]
    public void AssignedTicket_StartWorkByOtherTechnician_IsRejectedAndStaysNew()
    {
        var ticket = CreateTicketAssignedTo("Selin");

        var error = Record.Exception(() => ticket.StartWork("Okan"));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    [Fact]
    public void UnassignedTicket_StartWork_IsRejectedAndStaysNew()
    {
        var ticket = CreateNewTicket();

        var error = Record.Exception(() => ticket.StartWork("Selin"));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }
    // SR-20, IHD-38: a Closed ticket cannot be moved back to In Progress by StartWork.
    [Fact]
    public void ClosedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysClosed()
    {
        var ticket = CreateTicketAssignedTo("Selin");
        ticket.StartWork("Selin");
        ticket.ChangeStatus(TicketStatus.Resolved);
        ticket.Close();

        var error = Record.Exception(() => ticket.StartWork("Selin"));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    private static Ticket CreateNewTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101");

    private static Ticket CreateTicketAssignedTo(string technician)
    {
        var ticket = CreateNewTicket();
        ticket.Assign(technician);
        return ticket;
    }
}