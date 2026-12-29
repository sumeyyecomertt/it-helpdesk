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

    // IHD-93 / SR-13, SR-20: a ticket escalated to the IT Manager has no holder but is not New,
    // so IT staff cannot take it, before or after it is closed.
    [Fact]
    public void TicketWithoutHolder_NotNew_TakenByItStaff_IsRejectedAndUnchanged()
    {
        var ticket = CreateEscalatedTicket();

        var error = Record.Exception(() => ticket.Take("Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Only a New ticket can be taken", error.Message);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.AssignedTechnician);
    }

    [Fact]
    public void ClosedTicketWithoutHolder_TakenByItStaff_IsRejectedAndStaysClosed()
    {
        var ticket = CreateEscalatedTicket();
        ticket.ChangeStatus(TicketStatus.Resolved, "Kemal", UserRole.ITManager);
        ticket.Answer(RequesterAnswer.Confirm, "Ayse", UserRole.Requester);

        var error = Record.Exception(() => ticket.Take("Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Null(ticket.AssignedTechnician);
    }

    private static Ticket CreateNewTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101");

    // Normal ticket: the 3rd "Not solved" takes it from its holder and gives it to the IT Manager (SR-26).
    private static Ticket CreateEscalatedTicket()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");
        ticket.Take("Selin", UserRole.Technician);
        for (var i = 0; i < 3; i++)
        {
            ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
            ticket.Answer(RequesterAnswer.NotSolved, "Ayse", UserRole.Requester);
        }

        Assert.True(ticket.AssignedToItManager);
        return ticket;
    }
}