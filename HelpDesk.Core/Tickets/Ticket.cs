namespace HelpDesk.Core.Tickets;

using HelpDesk.Core.Users;

public class Ticket
{
    // IHD-22 / SR-06: every ticket needs "what happened" and "where".
    public Ticket(TimeProvider clock, string whatHappened, string where)
        : this(clock, whatHappened, where, TicketStatus.New)
    {
    }

    // Creates a ticket that is already in the given status.
    public Ticket(TimeProvider clock, string whatHappened, string where, TicketStatus status)
    {
        WhatHappened = Required(whatHappened, nameof(whatHappened), "What happened is required.");
        Where = Required(where, nameof(where), "Where is required.");
        Status = status;
        CreatedAt = clock.GetUtcNow();
    }

    // IHD-50: used only by Entity Framework Core when it reads a ticket from the database.
    // No business rule runs here; all rules stay in the public methods below.
    private Ticket()
    {
        WhatHappened = string.Empty;
        Where = string.Empty;
    }

    public TicketStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public string WhatHappened { get; }

    public string Where { get; }

    // The IT staff member holding the ticket (SR-13); null until the ticket is assigned.
    public string? AssignedTechnician { get; private set; }

    public void ChangeStatus(TicketStatus newStatus)
    {
        EnsureNotClosed();

        Status = newStatus;
    }

    // IHD-53 / SR-21: only the IT staff member holding the ticket may move it
    // to In Progress, On Hold, or Resolved.
    public void ChangeStatus(TicketStatus newStatus, string? user, UserRole role)
    {
        EnsureNotClosed();

        if (RequiresHolderPermission(newStatus))
        {
            EnsureHeldByItStaff(user, role, newStatus);
        }

        Status = newStatus;
    }

    // IHD-26: assigning needs a technician; the ticket stays New until the technician starts work.
    public void Assign(string? technician)
    {
        EnsureTechnicianGiven(technician);

        AssignedTechnician = technician;
    }

    // IHD-29: only the assigned technician can move the ticket to In Progress (SR-21, IHD-28).
    public void StartWork(string? technician)
    {
        EnsureNotClosed();
        EnsureAssignedTo(technician);

        Status = TicketStatus.InProgress;
    }

    // IHD-51 / SR-13: IT staff take a New ticket; it gets a holder and moves to In Progress.
    public void Take(string staffMember, UserRole role)
    {
        EnsureItStaff(role);
        EnsureNotHeld();

        AssignedTechnician = staffMember;
        Status = TicketStatus.InProgress;
    }

    // IHD-30: a ticket with status Resolved can be moved to Closed (IHD-15).
    public void Close()
    {
        EnsureResolved();

        Status = TicketStatus.Closed;
    }

    private static string Required(string value, string fieldName, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message, fieldName);
        }

        return value;
    }

    private static bool RequiresHolderPermission(TicketStatus status) =>
        status is TicketStatus.InProgress or TicketStatus.OnHold or TicketStatus.Resolved;

    private void EnsureNotClosed()
    {
        if (Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Current status: Closed. Allowed next statuses: none.");
        }
    }

    private bool IsAssignedTo(string? technician) =>
        AssignedTechnician is not null && technician == AssignedTechnician;

    private void EnsureHeldByItStaff(string? user, UserRole role, TicketStatus targetStatus)
    {
        if (role != UserRole.Technician || !IsAssignedTo(user))
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only the IT staff member holding the ticket can move it to {targetStatus}.");
        }
    }

    private void EnsureAssignedTo(string? technician)
    {
        if (!IsAssignedTo(technician))
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only the assigned technician can move the ticket to In Progress.");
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

    private void EnsureItStaff(UserRole role)
    {
        if (role != UserRole.Technician)
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only IT staff can take a ticket.");
        }
    }

    private void EnsureNotHeld()
    {
        if (AssignedTechnician is not null)
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. The ticket is already held by {AssignedTechnician}.");
        }
    }
}
