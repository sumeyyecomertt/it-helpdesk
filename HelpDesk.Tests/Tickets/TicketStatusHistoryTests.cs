using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-56 / SR-31: every successful status change is stored with
// old status, new status, role and time; rejected changes are not stored.
public class TicketStatusHistoryTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 12, 15, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void NewTicket_TechnicianTakesIt_StoresOneEntry()
    {
        var clock = new ManualClock(Start);
        var ticket = new Ticket(clock, "Printer is not working", "Floor 2");
        clock.Advance(TimeSpan.FromMinutes(5));

        ticket.Take("Selin", UserRole.Technician);

        var entry = Assert.Single(ticket.History);
        Assert.Equal(
            new StatusChange(TicketStatus.New, TicketStatus.InProgress,
                UserRole.Technician, Start.AddMinutes(5)),
            entry);
    }

    [Fact]
    public void HeldTicket_HolderMovesToOnHold_StoresEntryWithOldNewRoleAndTime()
    {
        var clock = new ManualClock(Start);
        var ticket = CreateTicketHeldBy("Selin", clock);
        clock.Advance(TimeSpan.FromMinutes(30));

        ticket.PutOnHold(OnHoldReason.WaitingForPart, "Selin", UserRole.Technician);

        Assert.Equal(2, ticket.History.Count);
        Assert.Equal(
            new StatusChange(TicketStatus.InProgress, TicketStatus.OnHold,
                UserRole.Technician, Start.AddMinutes(30)),
            ticket.History[1]);
    }

    [Fact]
    public void HeldTicket_RejectedChange_StoresNoEntry()
    {
        var clock = new ManualClock(Start);
        var ticket = CreateTicketHeldBy("Selin", clock);

        var exception = Record.Exception(
            () => ticket.ChangeStatus(TicketStatus.OnHold, "Okan", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(exception);
        var entry = Assert.Single(ticket.History);
        Assert.Equal(TicketStatus.InProgress, entry.NewStatus);
    }

    [Fact]
    public void SeveralChanges_HistoryIsInTimeOrder()
    {
        var clock = new ManualClock(Start);
        var ticket = CreateTicketHeldBy("Selin", clock);
        clock.Advance(TimeSpan.FromHours(1));
        ticket.PutOnHold(OnHoldReason.WaitingForPart, "Selin", UserRole.Technician);
        clock.Advance(TimeSpan.FromHours(2));
        ticket.ChangeStatus(TicketStatus.InProgress, "Selin", UserRole.Technician);

        Assert.Equal(
            new[] { TicketStatus.InProgress, TicketStatus.OnHold, TicketStatus.InProgress },
            ticket.History.Select(h => h.NewStatus));
        Assert.Equal(
            new[] { Start, Start.AddHours(1), Start.AddHours(3) },
            ticket.History.Select(h => h.ChangedAt));
    }

    private static Ticket CreateTicketHeldBy(string holder, ManualClock clock)
    {
        var ticket = new Ticket(clock, "Printer is not working", "Floor 2");
        ticket.Take(holder, UserRole.Technician);
        return ticket;
    }
}