using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-51 / SR-03, SR-13: IT staff can take a New ticket; requesters cannot,
// and a ticket that already has a holder cannot be taken by someone else.
public class TicketTakeTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 13, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void NewTicket_TakenByItStaff_GetsHolderAndMovesToInProgress()
    {
        var ticket = CreateNewTicket();

        ticket.Take("Selin", UserRole.Technician);

        Assert.Equal("Selin", ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void NewTicket_TakenByRequester_IsRejectedAndStaysNew()
    {
        var ticket = CreateNewTicket();

        var error = Record.Exception(() => ticket.Take("Ayse", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Null(ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    [Fact]
    public void HeldTicket_TakenByOtherItStaff_IsRejectedAndKeepsHolder()
    {
        var ticket = CreateNewTicket();
        ticket.Take("Selin", UserRole.Technician);

        var error = Record.Exception(() => ticket.Take("Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("Selin", ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    private static Ticket CreateNewTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101");
}