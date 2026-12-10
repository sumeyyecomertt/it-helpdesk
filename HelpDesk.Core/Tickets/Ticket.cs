namespace HelpDesk.Core.Tickets;

public class Ticket
{
    public Ticket(TimeProvider clock)
        : this(clock, TicketStatus.New)
    {
    }

    // Creates a ticket that is already in the given status.
    public Ticket(TimeProvider clock, TicketStatus status)
    {
        Status = status;
        CreatedAt = clock.GetUtcNow();
    }

    public TicketStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public string? AssignedTechnician { get; private set; }

    public void Assign(string? technician)
    {
        if (string.IsNullOrWhiteSpace(technician))
        {
            throw new InvalidOperationException(
                "Current status: New. A technician is required to assign the ticket.");
        }

        AssignedTechnician = technician;
        Status = TicketStatus.InProgress;
    }

            public void ChangeStatus(TicketStatus newStatus)
    {
        EnsureNotClosed();

        Status = newStatus;
    }

    private void EnsureNotClosed()
    {
        if (Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Current status: Closed. Allowed next statuses: none.");
        }
    }
}