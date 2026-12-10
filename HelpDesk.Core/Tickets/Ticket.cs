namespace HelpDesk.Core.Tickets;

public class Ticket
{
    public Ticket(TimeProvider clock)
    {
        Status = TicketStatus.New;
        CreatedAt = clock.GetUtcNow();
    }

    public TicketStatus Status { get; }

    public DateTimeOffset CreatedAt { get; }
}
