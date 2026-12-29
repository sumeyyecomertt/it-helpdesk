using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-53 / IHD-92 / SR-21: only the IT staff member holding the ticket may move it
// to In Progress, On Hold, or Resolved; the IT Manager may also move an In Progress
// ticket to Resolved (decision table R12, R13, R22).
public class TicketHolderPermissionTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 14, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void HeldTicket_HolderMovesToOnHold_ChangesStatusToOnHold()
    {
        var ticket = CreateTicketHeldBy("Selin");

        ticket.PutOnHold(OnHoldReason.WaitingForPart, "Selin", UserRole.Technician);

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

    // IHD-92 / SR-21, R13: the IT Manager may move an In Progress ticket to Resolved.
    [Fact]
    public void HeldTicket_ItManagerMovesToResolved_ChangesStatusToResolvedAndRecordsHistory()
    {
        var ticket = CreateTicketHeldBy("Selin");

        ticket.ChangeStatus(TicketStatus.Resolved, "Kemal", UserRole.ITManager);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(2, ticket.History.Count);
        Assert.Equal(
            new StatusChange(TicketStatus.InProgress, TicketStatus.Resolved, UserRole.ITManager, FixedNow),
            ticket.History[1]);
    }

    // IHD-92 / SR-21, SR-26 (IHD-55): Normal ticket escalated on 3rd "Not solved" (no technician holder)
    // can be resolved by the IT Manager.
    [Fact]
    public void EscalatedNormalTicket_ItManagerMovesToResolved_ChangesStatusToResolvedAndRecordsHistory()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse", TicketPriority.Normal);
        ticket.Take("Selin", UserRole.Technician);
        for (var i = 0; i < 3; i++)
        {
            ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
            ticket.Answer(RequesterAnswer.NotSolved, "Ayse", UserRole.Requester);
        }

        Assert.True(ticket.AssignedToItManager);
        Assert.Null(ticket.AssignedTechnician);

        ticket.ChangeStatus(TicketStatus.Resolved, "Kemal", UserRole.ITManager);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(UserRole.ITManager, ticket.History[^1].Role);
        Assert.Equal(TicketStatus.Resolved, ticket.History[^1].NewStatus);
    }

    // IHD-92 / SR-21, SR-26, CR-02 (IHD-61): Urgent ticket escalated on 2nd "Not solved" (no technician holder)
    // can be resolved by the IT Manager.
    [Fact]
    public void EscalatedUrgentTicket_ItManagerMovesToResolved_ChangesStatusToResolvedAndRecordsHistory()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Server down", "Warehouse 1", "Ayse", TicketPriority.Urgent);
        ticket.Take("Selin", UserRole.Technician);
        for (var i = 0; i < 2; i++)
        {
            ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician);
            ticket.Answer(RequesterAnswer.NotSolved, "Ayse", UserRole.Requester);
        }

        Assert.True(ticket.AssignedToItManager);
        Assert.Null(ticket.AssignedTechnician);

        ticket.ChangeStatus(TicketStatus.Resolved, "Kemal", UserRole.ITManager);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(UserRole.ITManager, ticket.History[^1].Role);
        Assert.Equal(TicketStatus.Resolved, ticket.History[^1].NewStatus);
    }

    // IHD-92 / SR-21, R12: IT Manager cannot move an In Progress ticket to On Hold.
    [Fact]
    public void HeldTicket_ItManagerMovesToOnHold_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.OnHold, "Kemal", UserRole.ITManager));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Single(ticket.History);
    }

    // IHD-92 / SR-21, R22: IT Manager cannot move an On Hold ticket back to In Progress.
    [Fact]
    public void HeldOnHoldTicket_ItManagerMovesToInProgress_IsRejectedAndStatusStaysUnchanged()
    {
        var ticket = CreateOnHoldTicketHeldBy("Selin");

        var error = Record.Exception(() =>
            ticket.ChangeStatus(TicketStatus.InProgress, "Kemal", UserRole.ITManager));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.OnHold, ticket.Status);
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