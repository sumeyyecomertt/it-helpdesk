using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-54 / SR-23, SR-24, SR-28: the requester of a Resolved ticket answers
// Confirm, Not solved or Not tested yet. Confirm closes the ticket; only the
// ticket's own requester may answer; an answer to a Closed ticket is rejected.
// ("Not solved" is IHD-55; automatic closing after "Not tested yet" is Sprint 3.)
public class TicketAnswerTests
{
    private const string Requester = "Ayse";

    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 14, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public void ResolvedTicket_ConfirmedByItsRequester_IsClosed()
    {
        var ticket = CreateTicket(TicketStatus.Resolved);

        ticket.Answer(RequesterAnswer.Confirm, Requester, UserRole.Requester);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void ResolvedTicket_AnsweredByAnotherRequester_IsRejectedAndStaysResolved()
    {
        var ticket = CreateTicket(TicketStatus.Resolved);

        var error = Record.Exception(
            () => ticket.Answer(RequesterAnswer.Confirm, "Mehmet", UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void ResolvedTicket_AnsweredByItStaff_IsRejectedAndStaysResolved()
    {
        var ticket = CreateTicket(TicketStatus.Resolved);

        var error = Record.Exception(
            () => ticket.Answer(RequesterAnswer.Confirm, "Selin", UserRole.Technician));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void ClosedTicket_AnsweredByItsRequester_IsRejectedAndStaysClosed()
    {
        var ticket = CreateTicket(TicketStatus.Closed);

        var error = Record.Exception(
            () => ticket.Answer(RequesterAnswer.Confirm, Requester, UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void ResolvedTicket_NotTestedYetByItsRequester_IsAcceptedAndStaysResolved()
    {
        var ticket = CreateTicket(TicketStatus.Resolved);

        var error = Record.Exception(
            () => ticket.Answer(RequesterAnswer.NotTestedYet, Requester, UserRole.Requester));

        Assert.Null(error);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void ResolvedTicket_UnknownAnswer_IsRejectedAndStaysResolved()
    {
        var ticket = CreateTicket(TicketStatus.Resolved);

        var error = Record.Exception(
            () => ticket.Answer((RequesterAnswer)99, Requester, UserRole.Requester));

        Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    private static Ticket CreateTicket(TicketStatus status) =>
        new(new FixedClock(FixedNow), "Printer not working", "Room 101", status, Requester);
}
