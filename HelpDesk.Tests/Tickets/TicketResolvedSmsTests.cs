using HelpDesk.Core.Notifications;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-71 / SR-22: when a ticket moves to Resolved, the requester gets one SMS
// through the simulated SMS service; no other change and no rejected change sends one.
public class TicketResolvedSmsTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 12, 23, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void HeldTicket_HolderMovesToResolved_SendsOneSmsToRequester()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: "Deniz");

        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician, sms);

        var message = Assert.Single(sms.Messages);
        Assert.Equal("Deniz", message.Recipient);
        Assert.Contains("Printer is not working", message.Text);
        Assert.Contains("resolved", message.Text);
    }

    [Fact]
    public void HeldTicket_ItManagerMovesToResolved_SendsOneSmsToRequester()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: "Deniz");

        ticket.ChangeStatus(TicketStatus.Resolved, "Kemal", UserRole.ITManager, sms);

        var message = Assert.Single(sms.Messages);
        Assert.Equal("Deniz", message.Recipient);
    }

    [Fact]
    public void HeldTicket_RejectedMoveToResolved_SendsNoSms()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: "Deniz");

        var exception = Record.Exception(
            () => ticket.ChangeStatus(TicketStatus.Resolved, "Okan", UserRole.Technician, sms));

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Empty(sms.Messages);
    }

    [Fact]
    public void NewTicket_RejectedMoveToResolved_SendsNoSms()
    {
        var sms = new SimulatedSmsService();
        var ticket = new Ticket(new ManualClock(Start), "Printer is not working", "Floor 2", "Deniz");

        var exception = Record.Exception(
            () => ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician, sms));

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Empty(sms.Messages);
    }

    [Fact]
    public void HeldTicket_HolderMovesToOnHold_SendsNoSms()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: "Deniz");

        ticket.ChangeStatus(TicketStatus.OnHold, "Selin", UserRole.Technician, sms);

        Assert.Empty(sms.Messages);
    }

    [Fact]
    public void ReopenedTicket_ResolvedAgain_SendsSecondSms()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: "Deniz");
        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician, sms);
        ticket.Answer(RequesterAnswer.NotSolved, "Deniz", UserRole.Requester);

        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician, sms);

        Assert.Equal(2, sms.Messages.Count);
        Assert.All(sms.Messages, m => Assert.Equal("Deniz", m.Recipient));
    }

    [Fact]
    public void TicketWithoutRequester_MovedToResolved_SendsNoSms()
    {
        var sms = new SimulatedSmsService();
        var ticket = CreateTicketHeldBy("Selin", requester: null);

        ticket.ChangeStatus(TicketStatus.Resolved, "Selin", UserRole.Technician, sms);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Empty(sms.Messages);
    }

    private static Ticket CreateTicketHeldBy(string holder, string? requester)
    {
        var ticket = new Ticket(new ManualClock(Start), "Printer is not working", "Floor 2", requester);
        ticket.Take(holder, UserRole.Technician);
        return ticket;
    }
}
