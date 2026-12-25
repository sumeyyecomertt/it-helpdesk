using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-76: rules that the coverage report (CI, IHD-60) showed as not tested.
public class TicketCoverageGapTests
{
    private const string Requester = "Ayse";

    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 25, 10, 30, 0, TimeSpan.Zero);

    // SR-23: only a Resolved ticket can be answered by its requester. An answer to a ticket that
    // is New, In Progress or On Hold is rejected; status and reopen count do not change, and the
    // message states the current status (SR-19).
    [Theory]
    [InlineData(TicketStatus.New, RequesterAnswer.Confirm, "New")]
    [InlineData(TicketStatus.InProgress, RequesterAnswer.NotSolved, "In Progress")]
    [InlineData(TicketStatus.OnHold, RequesterAnswer.NotTestedYet, "On Hold")]
    public void TicketNotResolved_AnsweredByItsRequester_IsRejectedAndUnchanged(
        TicketStatus status, RequesterAnswer answer, string statusName)
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer not working", "Room 101", status, Requester);

        var error = Record.Exception(() => ticket.Answer(answer, Requester, UserRole.Requester));

        var rejected = Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(
            $"Current status: {statusName}. Only a Resolved ticket can be answered.",
            rejected.Message);
        Assert.Equal(status, ticket.Status);
        Assert.Equal(0, ticket.ReopenCount);
    }

    // SR-19: the status names used in error messages ("Current status: ...").
    [Theory]
    [InlineData(TicketStatus.New, "New")]
    [InlineData(TicketStatus.InProgress, "In Progress")]
    [InlineData(TicketStatus.OnHold, "On Hold")]
    [InlineData(TicketStatus.Resolved, "Resolved")]
    [InlineData(TicketStatus.Closed, "Closed")]
    public void FormatStatus_ReturnsTheNameShownToUsers(TicketStatus status, string expected)
    {
        Assert.Equal(expected, Ticket.FormatStatus(status));
    }
}
