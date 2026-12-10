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

    // The IT staff member holding the ticket (SR-13); null until the ticket is assigned.
    public string? AssignedTechnician { get; private set; }

    public void ChangeStatus(TicketStatus newStatus)
    {
        EnsureNotClosed();

        Status = newStatus;
    }

    // IHD-26: assigning needs a technician; without one the ticket stays New (IHD-15).
    public void Assign(string? technician)
    {
        EnsureTechnicianGiven(technician);

        AssignedTechnician = technician;
        Status = TicketStatus.InProgress;
    }

    // IHD-30: a ticket with status Resolved can be moved to Closed (IHD-15).
    public void Close()
    {
        EnsureResolved();

        Status = TicketStatus.Closed;
    }

    private void EnsureNotClosed()
    {
        if (Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Current status: Closed. Allowed next statuses: none.");
        }
    }

    private void EnsureTechnicianGiven(string? technician)
    {
        if (string.IsNullOrWhiteSpace(technician))
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. A technician is required to assign the ticket.");
        }
    }

    private void EnsureResolved()
    {
        if (Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only a Resolved ticket can be closed.");
        }
    }
}
