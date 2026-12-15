using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-58 / SR-16: the IT Manager assigns an untaken ticket to an IT staff member
// or reassigns a held ticket to another one. IT staff and requesters cannot.
// The status does not change; only the holder changes.
public class TicketReassignTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 15, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void UntakenTicket_AssignedByItManager_GetsHolderAndStaysNew()
    {
        var ticket = CreateTicket();

        ticket.Reassign("Selin", UserRole.ITManager);

        Assert.Equal("Selin", ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.New, ticket.Status);
    }

    [Fact]
    public void HeldTicket_ReassignedByItManager_GetsNewHolderAndKeepsStatus()
    {
        var ticket = CreateTicket();
        ticket.Take("Selin", UserRole.Technician);

        ticket.Reassign("Okan", UserRole.ITManager);

        Assert.Equal("Okan", ticket.AssignedTechnician);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void HeldTicket_ReassignedByItStaff_IsRejectedAndHolderUnchanged()
    {
        var ticket = CreateTicket();
        ticket.Take("Selin", UserRole.Technician);

        var error = Record.Exception(() => ticket.Reassign("Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("Selin", ticket.AssignedTechnician);
    }

    [Fact]
    public void UntakenTicket_AssignedByRequester_IsRejectedAndHasNoHolder()
    {
        var ticket = CreateTicket();

        var error = Record.Exception(() => ticket.Reassign("Selin", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Null(ticket.AssignedTechnician);
    }

    [Fact]
    public void Reassign_WithoutNewHolder_IsRejected()
    {
        var ticket = CreateTicket();
        ticket.Take("Selin", UserRole.Technician);

        var error = Record.Exception(() => ticket.Reassign("  ", UserRole.ITManager));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal("Selin", ticket.AssignedTechnician);
    }

    [Fact]
    public void ClosedTicket_ReassignedByItManager_IsRejected()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", TicketStatus.Closed);

        var error = Record.Exception(() => ticket.Reassign("Okan", UserRole.ITManager));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Null(ticket.AssignedTechnician);
    }

    [Fact]
    public void EscalatedTicket_ReassignedByItManager_IsNoLongerWithTheItManager()
    {
        var ticket = CreateTicket();
        ticket.Take("Selin", UserRole.Technician);
        ResolveAndReopen(ticket); // 1st "Not solved": back to Selin
        ResolveAndReopen(ticket); // 2nd "Not solved": back to Selin
        ResolveAndReopen(ticket); // 3rd "Not solved": escalated to the IT Manager (SR-26)
        Assert.True(ticket.AssignedToItManager);

        ticket.Reassign("Okan", UserRole.ITManager);

        Assert.Equal("Okan", ticket.AssignedTechnician);
        Assert.False(ticket.AssignedToItManager);
    }

    private static Ticket CreateTicket() =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");

    private static void ResolveAndReopen(Ticket ticket)
    {
        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
        ticket.Answer(RequesterAnswer.NotSolved, "Ayse", UserRole.Requester);
    }
}
