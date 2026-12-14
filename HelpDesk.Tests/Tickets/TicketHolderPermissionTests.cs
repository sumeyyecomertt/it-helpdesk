using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-53 / SR-21: only the IT staff member holding the ticket may move it
// to In Progress, On Hold, or Resolved; anyone else is rejected and the status stays the same.
public class TicketHolderPermissionTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 14, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void HeldTicket_HolderMovesToOnHold_ChangesStatusToOnHold()
    {
        var ticket = CreateTicketHeldBy("Selin");

        ticket.ChangeStatus(TicketStatus.OnHold, "Selin", UserRole.Technician);

        Assert.Equal(TicketStatus.OnHold, ticket.Status);
    }

    [Fact]
    public void HeldOnHoldTicket_HolderMovesToInProgress_ChangesStatusToInProgress()
    {
        var ticket = CreateOnHoldTicketHeldBy("Selin");

        ticket.ChangeStatus(TicketStatus.InProgress, "Selin", UserRole.Technician);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void HeldTicket_HolderMovesToResolved_ChangesStatusToResolved()
    {
        var ticket = CreateTicketHeldBy("Selin");

        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void HeldTicket_OtherItStaffMovesToOnHold_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.OnHold, "Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void HeldOnHoldTicket_OtherItStaffMovesToInProgress_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateOnHoldTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.InProgress, "Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.OnHold, ticket.Status);
    }

    [Fact]
    public void HeldTicket_OtherItStaffMovesToResolved_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.Resolved, "Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void HeldTicket_RequesterMovesToOnHold_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.OnHold, "Ayse", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void HeldOnHoldTicket_RequesterMovesToInProgress_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateOnHoldTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.InProgress, "Ayse", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.OnHold, ticket.Status);
    }

    [Fact]
    public void HeldTicket_RequesterMovesToResolved_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.Resolved, "Ayse", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void ClosedTicket_HolderMovesToInProgress_IsRejectedAndStaysClosed()
    {
        var ticket = CreateTicketHeldBy("Selin");
        ticket.ChangeStatus(TicketStatus.Resolved);
        ticket.Close();

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.InProgress, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    private static Ticket CreateTicketHeldBy(string holder)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101");
        ticket.Take(holder, UserRole.Technician);
        return ticket;
    }

    private static Ticket CreateOnHoldTicketHeldBy(string holder)
    {
        var ticket = CreateTicketHeldBy(holder);
        ticket.ChangeStatus(TicketStatus.OnHold);
        return ticket;
    }
}
