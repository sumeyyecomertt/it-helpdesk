using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-26 / SR-13, SR-21, IHD-15: a ticket cannot be assigned without a technician;
// the assignment is rejected and the ticket stays New.
public class TicketAssignmentTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 10, 10, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NewTicket_AssignWithoutTechnician_IsRejectedAndStaysNew(string? technician)
    {
        var ticket = CreateNewTicket();

        var error = Record.Exception(() => ticket.Assign(technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.New, ticket.Status);
        Assert.Null(ticket.AssignedTechnician);
    }

    // IHD-29: assigning only sets the technician; the technician then starts work (StartWork).
    [Fact]
    public void NewTicket_AssignWithTechnician_SetsTechnicianAndStaysNew()
    {
        var ticket = CreateNewTicket();

        ticket.Assign("Selin");

        Assert.Equal("Selin", ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    private static Ticket CreateNewTicket() => new(new FixedClock(FixedNow), "Printer not working", "Room 101");
}