namespace HelpDesk.Core.Tickets;

public class Ticket
{
    public Ticket(TimeProvider clock, string whatHappened, string where)
    {
        Status = TicketStatus.New;
        CreatedAt = clock.GetUtcNow();
        WhatHappened = whatHappened;
        Where = where; 
    }

    public TicketStatus Status { get; }

    public DateTimeOffset CreatedAt { get; }

    public string WhatHappened { get; }
    public string Where { get; } 
}
