namespace HelpDesk.Core.Tickets;

public class Ticket
{
    public Ticket(TimeProvider clock, string whatHappened, string where)
    {
        WhatHappened = Required(whatHappened, nameof(whatHappened), "What happened is required.");
        Where = Required(where, nameof(where), "Where is required.");
        Status = TicketStatus.New;
        CreatedAt = clock.GetUtcNow();
    }

    public TicketStatus Status { get; }

    public DateTimeOffset CreatedAt { get; }

    public string WhatHappened { get; }

    public string Where { get; }

    private static string Required(string value, string fieldName, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message, fieldName);
        }

        return value;
    }
}