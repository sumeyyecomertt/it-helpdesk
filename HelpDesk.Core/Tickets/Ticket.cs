namespace HelpDesk.Core.Tickets;

using HelpDesk.Core.Users;

public class Ticket
{
    // IHD-22 / SR-06: every ticket needs "what happened" and "where".
    public Ticket(TimeProvider clock, string whatHappened, string where, string? requester = null, TicketPriority? priority = null)
        : this(clock, whatHappened, where, TicketStatus.New, requester, priority)
    {
    }

    // Creates a ticket that is already in the given status.
    public Ticket(TimeProvider clock, string whatHappened, string where, TicketStatus status, string? requester = null, TicketPriority? priority = null)
    {
        WhatHappened = Required(whatHappened, nameof(whatHappened), "What happened is required.");
        Where = Required(where, nameof(where), "Where is required.");
        Status = status;
        Requester = requester;
        CreatedAt = clock.GetUtcNow();
        _clock = clock;
        Priority = ResolvePriority(priority);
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

    // IHD-54: the user who reported the problem; only this user may answer a Resolved ticket (SR-23).
    public string? Requester { get; private set; }

    // The IT staff member holding the ticket (SR-13); null until the ticket is assigned.
    public string? AssignedTechnician { get; private set; }

    // IHD-55 / SR-26, changed by IHD-61 / CR-02: "Not solved" answers that still return the
    // ticket to the same holder. An Urgent ticket goes to the IT Manager one answer earlier.
    private const int MaxReopensWithSameHolder = 2;
    private const int MaxReopensWithSameHolderWhenUrgent = 1;

    // IHD-55 / SR-25: how many times the requester answered "Not solved".
    public int ReopenCount { get; private set; }

    // IHD-55 / SR-26: true when the ticket was taken from its holder and given to the IT Manager.
    public bool AssignedToItManager { get; private set; }

    // IHD-55 / SR-26, SR-34: true when the ticket is flagged for the IT Manager on the dashboard.
    public bool FlaggedForItManager { get; private set; }

    // IHD-57 / SR-07, SR-11: ticket priority (Normal or Urgent) and reason when lowered.
    public TicketPriority Priority { get; private set; } = TicketPriority.Normal;

    public string? PriorityLoweringReason { get; private set; }

    // IHD-57 / SR-12: ticket type set by IT staff.
    public TicketType? Type { get; private set; }

    
    // IHD-56 / SR-31: the ticket's status history, oldest first.
    private readonly List<StatusChange> _history = new();

    public IReadOnlyList<StatusChange> History => _history;

    // IHD-56: the clock used to time each status change (SR-32: adjustable in tests).
    private readonly TimeProvider _clock = TimeProvider.System;

    public void ChangeStatus(TicketStatus newStatus)
    {
        EnsureNotClosed();

        Status = newStatus;
    }

    // IHD-53 / SR-21: only the IT staff member holding the ticket may move it
    // to In Progress, On Hold, or Resolved.
    // IHD-56 / SR-31: a successful change is stored in the history.
    public void ChangeStatus(TicketStatus newStatus, string? user, UserRole role)
    {
        EnsureNotClosed();

        if (RequiresHolderPermission(newStatus))
        {
            EnsureHeldByItStaff(user, role, newStatus);
        }

        MoveTo(newStatus, role);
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
    // IHD-56 / SR-31: taking the ticket is stored in the history.
    public void Take(string staffMember, UserRole role)
    {
        EnsureItStaff(role);
        EnsureNotHeld();

        AssignedTechnician = staffMember;
        MoveTo(TicketStatus.InProgress, role);
    }

    // IHD-58 / SR-16: the IT Manager assigns or reassigns the ticket to an IT staff member.
    public void Reassign(string? newHolder, UserRole role)
    {
        EnsureNotClosed();
        EnsureItManager(role);
        EnsureTechnicianGiven(newHolder);

        AssignedTechnician = newHolder;
        AssignedToItManager = false;
    }

    // IHD-30: a ticket with status Resolved can be moved to Closed (IHD-15).
    public void Close()
    {
        EnsureResolved();

        Status = TicketStatus.Closed;
    }

    // IHD-54 / SR-23, SR-24, SR-28: the requester answers a Resolved ticket.
    public void Answer(RequesterAnswer answer, string? user, UserRole role)
    {
        EnsureNotClosed();
        EnsureKnownAnswer(answer);
        EnsureAnsweredByRequester(user, role);
        EnsureResolvedBeforeAnswer();

        switch (answer)
        {
            case RequesterAnswer.Confirm:
                // SR-24: confirmation is the normal way to close (Resolved -> Closed).
                Close();
                break;
            case RequesterAnswer.NotTestedYet:
                // The ticket stays Resolved; automatic closing comes in Sprint 3 (SR-27).
                break;
            case RequesterAnswer.NotSolved:
                // SR-25, SR-26: back to In Progress; escalated to the IT Manager after the limit.
                Reopen();
                break;
        }
    }

    // IHD-57 / SR-07, SR-11: only IT staff can change priority; lowering Urgent to Normal requires a reason.
    public void ChangePriority(TicketPriority newPriority, UserRole role, string? reason = null)
    {
        EnsureNotClosed();
        EnsureKnownPriority(newPriority, nameof(newPriority));
        EnsureItStaffMember(role, "change ticket priority");

        if (Priority == TicketPriority.Urgent && newPriority == TicketPriority.Normal)
        {
            PriorityLoweringReason = Required(reason ?? string.Empty, nameof(reason),
                "A reason is required when lowering priority from Urgent to Normal.");
        }
        else if (newPriority == TicketPriority.Urgent)
        {
            PriorityLoweringReason = null;
        }

        Priority = newPriority;
    }

    // IHD-57 / SR-12: only IT staff can set the ticket type from the allowed list.
    public void SetType(TicketType type, UserRole role)
    {
        EnsureNotClosed();
        EnsureKnownTicketType(type);
        EnsureItStaffMember(role, "set ticket type");

        Type = type;
    }

        // IHD-56 / SR-31: every successful status change goes through here,
    // so it is always stored in the history with the role and time.
    private void MoveTo(TicketStatus newStatus, UserRole role)
    {
        _history.Add(new StatusChange(Status, newStatus, role, _clock.GetUtcNow()));
        Status = newStatus;
    }
    
    private void Reopen()
    {
        ReopenCount++;
        Status = TicketStatus.InProgress;

        if (ReopenCount > ReopensAllowedWithSameHolder())
        {
            EscalateToItManager();
        }
    }

    // CR-02: the priority at the time of the answer decides the limit.
    private int ReopensAllowedWithSameHolder() =>
        Priority == TicketPriority.Urgent ? MaxReopensWithSameHolderWhenUrgent : MaxReopensWithSameHolder;

    private void EscalateToItManager()
    {
        AssignedTechnician = null;
        AssignedToItManager = true;
        FlaggedForItManager = true;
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

    private void EnsureItManager(UserRole role)
    {
        if (role != UserRole.ITManager)
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only the IT Manager can assign or reassign a ticket.");
        }
    }

    private void EnsureKnownAnswer(RequesterAnswer answer)
    {
        if (!Enum.IsDefined(answer))
        {
            throw new ArgumentOutOfRangeException(nameof(answer), answer,
                $"Current status: {Status}. The answer must be Confirm, Not solved or Not tested yet.");
        }
    }

    private bool IsRequester(string? user, UserRole role) =>
        role == UserRole.Requester && Requester is not null && user == Requester;

    private void EnsureAnsweredByRequester(string? user, UserRole role)
    {
        if (!IsRequester(user, role))
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only the requester of the ticket can answer.");
        }
    }

    private void EnsureResolvedBeforeAnswer()
    {
        if (Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only a Resolved ticket can be answered.");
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

    private static TicketPriority ResolvePriority(TicketPriority? priority)
    {
        var resolved = priority ?? TicketPriority.Normal;
        EnsureKnownPriority(resolved, nameof(priority));
        return resolved;
    }

    private static void EnsureKnownPriority(TicketPriority priority, string paramName)
    {
        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(paramName, priority, "Priority must be Normal or Urgent.");
        }
    }

    private static void EnsureKnownTicketType(TicketType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Ticket type is not in the allowed list.");
        }
    }

    private void EnsureItStaffMember(UserRole role, string action)
    {
        if (role is not (UserRole.Technician or UserRole.ITManager))
        {
            throw new InvalidOperationException(
                $"Current status: {Status}. Only IT staff can {action}.");
        }
    }
}
