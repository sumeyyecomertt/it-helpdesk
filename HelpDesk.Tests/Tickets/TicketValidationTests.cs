using HelpDesk.Core.Tickets;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-22 / SR-06: a ticket without "what happened" or "where" is not created.
public class TicketValidationTests
{
    private static readonly FixedClock Clock =
        new(new DateTimeOffset(2026, 12, 10, 10, 30, 0, TimeSpan.Zero));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Ticket_without_what_happened_is_rejected(string whatHappened)
    {
        var error = Assert.Throws<ArgumentException>(
            () => new Ticket(Clock, whatHappened, "Room 101"));

        Assert.Equal("whatHappened", error.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Ticket_without_where_is_rejected(string where)
    {
        var error = Assert.Throws<ArgumentException>(
            () => new Ticket(Clock, "Printer not working", where));

        Assert.Equal("where", error.ParamName);
    }
}