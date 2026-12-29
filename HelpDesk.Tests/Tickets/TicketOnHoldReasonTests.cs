using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// SR-36: moving a ticket to On Hold requires a reason (waiting for part, waiting for user,
// waiting for external company); the reason is kept while the ticket is On Hold.
public class TicketOnHoldReasonTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(OnHoldReason.WaitingForPart)]
    [InlineData(OnHoldReason.WaitingForUser)]
    [InlineData(OnHoldReason.WaitingForExternalCompany)]
    public void HeldTicket_HolderPutsOnHoldWithReason_IsOnHoldWithThatReason(OnHoldReason reason)
    {
        var ticket = CreateTicketHeldBy("Selin");

        ticket.PutOnHold(reason, "Selin", UserRole.Technician);

        Assert.Equal(TicketStatus.OnHold, ticket.Status);
        Assert.Equal(reason, ticket.OnHoldReason);
    }

    [Fact]
    public void HeldTicket_MovedToOnHoldWithoutReason_IsRejectedAndStaysInProgress()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(
            () => ticket.ChangeStatus(TicketStatus.OnHold, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Contains("A reason is required", error.Message);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.OnHoldReason);
        Assert.Single(ticket.History);
    }

    [Fact]
    public void HeldTicket_OtherStaffPutsOnHold_IsRejectedAndHasNoReason()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(
            () => ticket.PutOnHold(OnHoldReason.WaitingForPart, "Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.OnHoldReason);
    }

    [Fact]
    public void HeldTicket_UnknownReason_IsRejected()
    {
        var ticket = CreateTicketHeldBy("Selin");

        var error = Record.Exception(
            () => ticket.PutOnHold((OnHoldReason)99, "Selin", UserRole.Technician));

        Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void OnHoldTicket_HolderContinuesWork_ReasonIsRemoved()
    {
        var ticket = CreateTicketHeldBy("Selin");
        ticket.PutOnHold(OnHoldReason.WaitingForUser, "Selin", UserRole.Technician);

        ticket.ChangeStatus(TicketStatus.InProgress, "Selin", UserRole.Technician);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.OnHoldReason);
    }

    private static Ticket CreateTicketHeldBy(string holder)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Label printer jam", "Warehouse 1", "Ayse");
        ticket.Take(holder, UserRole.Technician);
        return ticket;
    }
}
