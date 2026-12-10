namespace HelpDesk.Core.Tickets;

public class Ticket
{
    public Ticket(TimeProvider clock)
    {
        throw new NotImplementedException();
    }

    public TicketStatus Status { get; }

    public DateTimeOffset CreatedAt { get; }
}
