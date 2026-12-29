using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-91 / SR-18, SR-19, SR-31: only allowed status transitions succeed;
// disallowed transitions are rejected with current status + allowed next statuses
// and write no history entry.
public class TicketStatusTransitionTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 17, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(TicketStatus.New)]
    [InlineData(TicketStatus.OnHold)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void NewTicket_DisallowedTransition_IsRejectedWithAllowedNextStatusesAndNoHistory(TicketStatus target)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");

        var error = Record.Exception(() => ticket.ChangeStatus(target));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: New", error.Message);
        Assert.Contains("Allowed next statuses: In Progress", error.Message);
        Assert.Equal(TicketStatus.New, ticket.Status);
        Assert.Empty(ticket.History);
    }

    [Theory]
    [InlineData(TicketStatus.OnHold)]
    [InlineData(TicketStatus.Resolved)]
    public void AssignedNewTicket_HolderSkipsInProgress_IsRejectedWithAllowedNextStatusesAndNoHistory(TicketStatus target)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");
        ticket.Reassign("Selin", UserRole.ITManager);

        var error = Record.Exception(() => ticket.ChangeStatus(target, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: New", error.Message);
        Assert.Contains("Allowed next statuses: In Progress", error.Message);
        Assert.Equal(TicketStatus.New, ticket.Status);
        Assert.Empty(ticket.History);
    }

    [Theory]
    [InlineData(TicketStatus.New)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public void InProgressTicket_DisallowedTransition_IsRejectedWithAllowedNextStatusesAndNoNewHistory(TicketStatus target)
    {
        var ticket = CreateHeldInProgressTicket("Selin");

        var error = Record.Exception(() => ticket.ChangeStatus(target, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: In Progress", error.Message);
        Assert.Contains("Allowed next statuses: On Hold, Resolved", error.Message);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Single(ticket.History);
    }

    [Theory]
    [InlineData(TicketStatus.New)]
    [InlineData(TicketStatus.OnHold)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void OnHoldTicket_DisallowedTransition_IsRejectedWithAllowedNextStatusesAndNoNewHistory(TicketStatus target)
    {
        var ticket = CreateHeldInProgressTicket("Selin");
        ticket.PutOnHold(OnHoldReason.WaitingForPart, "Selin", UserRole.Technician);

        var error = Record.Exception(() => ticket.ChangeStatus(target, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: On Hold", error.Message);
        Assert.Contains("Allowed next statuses: In Progress", error.Message);
        Assert.Equal(TicketStatus.OnHold, ticket.Status);
        Assert.Equal(2, ticket.History.Count);
    }

    [Theory]
    [InlineData(TicketStatus.New)]
    [InlineData(TicketStatus.OnHold)]
    [InlineData(TicketStatus.Resolved)]
    public void ResolvedTicket_DisallowedTransition_IsRejectedWithAllowedNextStatusesAndNoNewHistory(TicketStatus target)
    {
        var ticket = CreateHeldResolvedTicket("Selin");

        var error = Record.Exception(() => ticket.ChangeStatus(target, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: Resolved", error.Message);
        Assert.Contains("Allowed next statuses: Closed, In Progress", error.Message);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(2, ticket.History.Count);
    }

    // Decision table R37: only the requester may reopen a Resolved ticket via Answer(NotSolved).
    [Fact]
    public void ResolvedTicket_HolderMovesToInProgressViaChangeStatus_IsRejectedAndNoNewHistory()
    {
        var ticket = CreateHeldResolvedTicket("Selin");

        var error = Record.Exception(() => ticket.ChangeStatus(TicketStatus.InProgress, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: Resolved", error.Message);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(2, ticket.History.Count);
    }

    [Fact]
    public void ResolvedTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysResolved()
    {
        var ticket = CreateHeldResolvedTicket("Selin");

        var error = Record.Exception(() => ticket.StartWork("Selin"));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: Resolved", error.Message);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void InProgressTicket_StartWorkByAssignedTechnician_IsRejectedAndStaysInProgress()
    {
        var ticket = CreateHeldInProgressTicket("Selin");

        var error = Record.Exception(() => ticket.StartWork("Selin"));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("Current status: In Progress", error.Message);
        Assert.Contains("Allowed next statuses: On Hold, Resolved", error.Message);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    private static Ticket CreateHeldInProgressTicket(string holder)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", "Ayse");
        ticket.Take(holder, UserRole.Technician);
        return ticket;
    }

    private static Ticket CreateHeldResolvedTicket(string holder)
    {
        var ticket = CreateHeldInProgressTicket(holder);
        ticket.ChangeStatus(TicketStatus.Resolved, holder, UserRole.Technician);
        return ticket;
    }
}