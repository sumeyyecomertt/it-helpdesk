namespace HelpDesk.Core.Tickets;

using HelpDesk.Core.Calendar;
using HelpDesk.Core.Notifications;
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

    // IHD-69 / SR-29: response targets for moving a New ticket to In Progress, in working time (SR-30).
    private static readonly TimeSpan UrgentResponseLimit = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan NormalResponseLimit = TimeSpan.FromHours(4);

    private TimeSpan ResponseLimit =>
        Priority == TicketPriority.Urgent ? UrgentResponseLimit : NormalResponseLimit;

    // IHD-69 / SR-29, SR-32: a New ticket is overdue when more working time than its response
    // limit has passed since it was created. Reaching the limit exactly is not overdue.
    public bool IsOverdue() => IsOverdue(_clock.GetUtcNow());

    // IHD-73 / SR-32: the same rule at a given moment, so the dashboard can use the application clock.
    public bool IsOverdue(DateTimeOffset now) =>
        Status == TicketStatus.New
        && BusinessCalendar.WorkingTimeBetween(CreatedAt, now) > ResponseLimit;
    
            // IHD-70 / SR-27: when the ticket last moved to Resolved; the automatic closing period starts here.
    // A "Not tested yet" answer does not change it.
    public DateTimeOffset? ResolvedAt { get; private set; }

    // IHD-70 / SR-27: default automatic closing period (2 business days, SR-30).
    private const int AutoCloseBusinessDays = 2;

        // IHD-70 / SR-27, SR-32: the ticket is due when the clock reaches
    // 2 business days after it was resolved, at the same time of day.
    private bool IsAutoCloseDue(DateTimeOffset now) =>
        Status == TicketStatus.Resolved
        && ResolvedAt is { } resolvedAt
        && now >= AutoCloseDueAt(resolvedAt);

    private static DateTimeOffset AutoCloseDueAt(DateTimeOffset resolvedAt) =>
        BusinessCalendar.AddBusinessDays(resolvedAt, AutoCloseBusinessDays);

    // IHD-70 / SR-27: closes a Resolved ticket automatically when the closing period has passed.
    public bool CloseAutomaticallyIfDue() => CloseAutomaticallyIfDue(_clock.GetUtcNow());

    // IHD-70 fix / SR-27, SR-32: the same rule at a given moment, so the API can use the
    // application clock (a ticket read from the database does not have the test clock).
    public bool CloseAutomaticallyIfDue(DateTimeOffset now)
    {
        if (!IsAutoCloseDue(now))
        {
            return false;
        }

        ClosedAt = AutoCloseDueAt(ResolvedAt!.Value);
        ClosedAutomatically = true;
        Status = TicketStatus.Closed;
        return true;
    }

    // IHD-73 / SR-35: when the ticket was closed; null while it is not closed.
    public DateTimeOffset? ClosedAt { get; private set; }

    // IHD-73 / SR-46: the start of the current On Hold period, and the total of finished periods.
    public DateTimeOffset? OnHoldSince { get; private set; }

    public TimeSpan TimeOnHold { get; private set; }

    // SR-36: why the ticket is On Hold; null when it is not On Hold.
    public OnHoldReason? OnHoldReason { get; private set; }

    // SR-47: when the ticket first moved from New to In Progress (taken by IT staff); null while New.
    public DateTimeOffset? TakenAt { get; private set; }

    // SR-47: true when the ticket was closed automatically after 2 business days (SR-27),
    // false when the requester confirmed the solution.
    public bool ClosedAutomatically { get; private set; }

    // IHD-56: the clock used to time each status change (SR-32: adjustable in tests).
    private TimeProvider _clock = TimeProvider.System;

    // SR-32: a ticket read from the database does not get a clock from its constructor, so the
    // store gives it the application clock. Then status changes made through the API (taken,
    // resolved, closed, On Hold) are timed with the same clock as ticket creation.
    public void UseClock(TimeProvider clock) => _clock = clock;

    // IHD-91 / SR-18: checks whether a direct status change from the current status is allowed.
    public bool CanChangeStatusTo(TicketStatus newStatus) =>
        (Status, newStatus) is
            (TicketStatus.New, TicketStatus.InProgress) or
            (TicketStatus.InProgress, TicketStatus.OnHold) or
            (TicketStatus.InProgress, TicketStatus.Resolved) or
            (TicketStatus.OnHold, TicketStatus.InProgress);

    public void ChangeStatus(TicketStatus newStatus)
    {
        EnsureNotClosed();
        EnsureCanChangeStatusTo(newStatus);

        RememberWhenTaken(newStatus);
        RememberWhenResolved(newStatus);
        TrackOnHold(newStatus);
        Status = newStatus;
    }

    // IHD-53 / IHD-91 / IHD-92 / SR-18, SR-19, SR-21: validates allowed transitions;
    // only the IT staff member holding the ticket may move it to In Progress, On Hold,
    // or Resolved, and the IT Manager may also move an In Progress ticket to Resolved.
    // IHD-56 / SR-31: a successful change is stored in the history.
    // IHD-71 / SR-22: moving to Resolved sends an SMS to the requester through the given service.
    // SR-36: moving to On Hold needs a reason, so it goes through PutOnHold; here it is rejected.
    public void ChangeStatus(TicketStatus newStatus, string? user, UserRole role, ISmsService? sms = null) =>
        ChangeStatusChecked(newStatus, user, role, sms, onHoldReason: null);

    // SR-36: the holder puts the ticket On Hold with one of the allowed reasons;
    // the reason is shown to the requester until the ticket leaves On Hold.
    public void PutOnHold(OnHoldReason reason, string? user, UserRole role)
    {
        EnsureKnownOnHoldReason(reason);
        ChangeStatusChecked(TicketStatus.OnHold, user, role, sms: null, onHoldReason: reason);
    }

    private void ChangeStatusChecked(TicketStatus newStatus, string? user, UserRole role, ISmsService? sms, OnHoldReason? onHoldReason)
    {
        EnsureNotClosed();
        EnsureCanChangeStatusTo(newStatus);

        if (RequiresHolderPermission(newStatus))
        {
            EnsureHeldByItStaff(user, role, newStatus);
        }

        if (newStatus == TicketStatus.OnHold && onHoldReason is null)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. A reason is required to put the ticket On Hold: waiting for part, waiting for user or waiting for external company.");
        }

        MoveTo(newStatus, role);
        OnHoldReason = newStatus == TicketStatus.OnHold ? onHoldReason : null;
        NotifyRequesterIfResolved(newStatus, sms);
    }

    // IHD-26: assigning needs a technician; the ticket stays New until the technician starts work.
    public void Assign(string? technician)
    {
        EnsureTechnicianGiven(technician);

        AssignedTechnician = technician;
    }

    // IHD-29 / IHD-91: only the assigned technician can move the ticket to In Progress (SR-18, SR-21, IHD-28).
    public void StartWork(string? technician)
    {
        EnsureNotClosed();
        EnsureCanChangeStatusTo(TicketStatus.InProgress);
        EnsureAssignedTo(technician);

        RememberWhenTaken(TicketStatus.InProgress);
        TrackOnHold(TicketStatus.InProgress);
        Status = TicketStatus.InProgress;
    }

    // IHD-51 / SR-13: IT staff take a New ticket; it gets a holder and moves to In Progress.
    // IHD-56 / SR-31: taking the ticket is stored in the history.
    // IHD-93 / SR-13, SR-20: only a New ticket can be taken. A ticket escalated to the IT Manager
    // has no holder but is not New; the IT Manager assigns or resolves it.
    public void Take(string staffMember, UserRole role)
    {
        EnsureItStaff(role);
        EnsureNotHeld();
        EnsureNewForTake();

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

        ClosedAt = _clock.GetUtcNow();
        Status = TicketStatus.Closed;
    }

    // IHD-94 / SR-24, R33: a user closes a Resolved ticket; only the ticket's requester may,
    // because closing means confirming the solution. Automatic closing (SR-27) is separate.
    public void Close(string? user, UserRole role)
    {
        EnsureResolved();

        if (!IsRequester(user, role))
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only the requester of the ticket can close it by confirming the solution.");
        }

        Close();
    }

    // SR-42: who sees an overdue ticket in their overdue notifications. Urgent: the IT Manager and
    // all IT staff; Normal: only the IT Manager. The requester is never notified, and the
    // priority is not changed.
    public bool IsOverdueNotificationFor(UserRole role, DateTimeOffset now) =>
        IsOverdue(now) && role switch
        {
            UserRole.ITManager => true,
            UserRole.Technician => Priority == TicketPriority.Urgent,
            _ => false
        };

    // SR-47, SR-29: the ticket was taken (moved to In Progress) within its response limit in working time.
    public bool WasTakenWithinTarget() =>
        TakenAt is { } takenAt
        && BusinessCalendar.WorkingTimeBetween(CreatedAt, takenAt) <= ResponseLimit;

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
                               
                // SR-27: the ticket stays Resolved; the automatic closing period is not restarted (IHD-70).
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
        RememberWhenTaken(newStatus);
        RememberWhenResolved(newStatus);
        TrackOnHold(newStatus);
        Status = newStatus;
    }

    // SR-47: call before the status changes; only the first move from New to In Progress counts.
    private void RememberWhenTaken(TicketStatus newStatus)
    {
        if (Status == TicketStatus.New && newStatus == TicketStatus.InProgress && TakenAt is null)
        {
            TakenAt = _clock.GetUtcNow();
        }
    }

    // IHD-73 / SR-46: call before the status changes.
    // SR-36: leaving On Hold also removes the reason.
    private void TrackOnHold(TicketStatus newStatus)
    {
        if (newStatus == TicketStatus.OnHold)
        {
            OnHoldSince = _clock.GetUtcNow();
        }
        else if (OnHoldSince is { } since)
        {
            TimeOnHold += _clock.GetUtcNow() - since;
            OnHoldSince = null;
            OnHoldReason = null;
        }
    }

    // IHD-71 / SR-22: runs only after a successful change, so a rejected change sends no SMS.
    // A ticket without a requester has nobody to notify.
    private void NotifyRequesterIfResolved(TicketStatus newStatus, ISmsService? sms)
    {
        if (newStatus != TicketStatus.Resolved || sms is null || Requester is null)
        {
            return;
        }

        sms.Send(Requester, ResolvedSmsText());
    }

    private string ResolvedSmsText() =>
        $"Your help desk ticket \"{WhatHappened}\" has been resolved. Please confirm whether the problem is solved.";

    // IHD-70 / SR-27: the closing period starts each time the ticket moves to Resolved.
    private void RememberWhenResolved(TicketStatus newStatus)
    {
        if (newStatus == TicketStatus.Resolved)
        {
            ResolvedAt = _clock.GetUtcNow();
        }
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

    // IHD-91 / SR-18, SR-19: reject every transition not allowed from the current status,
    // stating the current status and the allowed next statuses.
    private void EnsureCanChangeStatusTo(TicketStatus newStatus)
    {
        if (CanChangeStatusTo(newStatus))
        {
            return;
        }

        if (Status == TicketStatus.Resolved && newStatus == TicketStatus.InProgress)
        {
            throw new InvalidOperationException(
                "Current status: Resolved. Allowed next statuses: Closed, In Progress. Only the requester can reopen a Resolved ticket with a Not solved answer.");
        }

        throw new InvalidOperationException(
            $"Current status: {FormatStatus(Status)}. Allowed next statuses: {AllowedNextStatuses(Status)}.");
    }

    public static string FormatStatus(TicketStatus status) => status switch
    {
        TicketStatus.New => "New",
        TicketStatus.InProgress => "In Progress",
        TicketStatus.OnHold => "On Hold",
        TicketStatus.Resolved => "Resolved",
        TicketStatus.Closed => "Closed",
        _ => status.ToString()
    };

    private static string AllowedNextStatuses(TicketStatus status) => status switch
    {
        TicketStatus.New => "In Progress",
        TicketStatus.InProgress => "On Hold, Resolved",
        TicketStatus.OnHold => "In Progress",
        TicketStatus.Resolved => "Closed, In Progress",
        TicketStatus.Closed => "none",
        _ => "none"
    };

    private bool IsAssignedTo(string? technician) =>
        AssignedTechnician is not null && technician == AssignedTechnician;

    // IHD-53 / IHD-92 / SR-21 (R12, R13, R22): holding Technician may move to In Progress, On Hold, or Resolved;
    // IT Manager may also move an In Progress ticket to Resolved without being AssignedTechnician.
    private void EnsureHeldByItStaff(string? user, UserRole role, TicketStatus targetStatus)
    {
        var isHoldingTechnician = role == UserRole.Technician && IsAssignedTo(user);
        var isItManagerResolving = targetStatus == TicketStatus.Resolved && role == UserRole.ITManager;

        if (isHoldingTechnician || isItManagerResolving)
        {
            return;
        }

        var allowedActor = targetStatus == TicketStatus.Resolved
            ? "Only the IT staff member holding the ticket or the IT Manager can move it to Resolved."
            : $"Only the IT staff member holding the ticket can move it to {FormatStatus(targetStatus)}.";

        throw new InvalidOperationException(
            $"Current status: {FormatStatus(Status)}. {allowedActor}");
    }

    private void EnsureAssignedTo(string? technician)
    {
        if (!IsAssignedTo(technician))
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only the assigned technician can move the ticket to In Progress.");
        }
    }

    private void EnsureTechnicianGiven(string? technician)
    {
        if (string.IsNullOrWhiteSpace(technician))
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. A technician is required to assign the ticket.");
        }
    }

    private void EnsureItManager(UserRole role)
    {
        if (role != UserRole.ITManager)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only the IT Manager can assign or reassign a ticket.");
        }
    }

    private void EnsureKnownAnswer(RequesterAnswer answer)
    {
        if (!Enum.IsDefined(answer))
        {
            throw new ArgumentOutOfRangeException(nameof(answer), answer,
                $"Current status: {FormatStatus(Status)}. The answer must be Confirm, Not solved or Not tested yet.");
        }
    }

    private bool IsRequester(string? user, UserRole role) =>
        role == UserRole.Requester && Requester is not null && user == Requester;

    private void EnsureAnsweredByRequester(string? user, UserRole role)
    {
        if (!IsRequester(user, role))
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only the requester of the ticket can answer.");
        }
    }

    private void EnsureResolvedBeforeAnswer()
    {
        if (Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only a Resolved ticket can be answered.");
        }
    }

    private void EnsureResolved()
    {
        if (Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Allowed next statuses: {AllowedNextStatuses(Status)}. Only a Resolved ticket can be closed.");
        }
    }

    private void EnsureItStaff(UserRole role)
    {
        if (role != UserRole.Technician)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only IT staff can take a ticket.");
        }
    }

    private void EnsureNotHeld()
    {
        if (AssignedTechnician is not null)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. The ticket is already held by {AssignedTechnician}.");
        }
    }

    private void EnsureNewForTake()
    {
        if (Status != TicketStatus.New)
        {
            throw new InvalidOperationException(
                $"Current status: {FormatStatus(Status)}. Only a New ticket can be taken.");
        }
    }

    private static void EnsureKnownOnHoldReason(OnHoldReason reason)
    {
        if (!Enum.IsDefined(reason))
        {
            throw new ArgumentOutOfRangeException(nameof(reason), reason,
                "The On Hold reason must be waiting for part, waiting for user or waiting for external company.");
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
                $"Current status: {FormatStatus(Status)}. Only IT staff can {action}.");
        }
    }
}